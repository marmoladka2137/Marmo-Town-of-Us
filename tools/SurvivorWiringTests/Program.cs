using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using System.Xml.Linq;

using var stream = File.OpenRead(args[0]);
using var pe = new PEReader(stream);
var md = pe.GetMetadataReader();
var types = md.TypeDefinitions.GroupBy(h => md.GetString(md.GetTypeDefinition(h).Name)).ToDictionary(g => g.Key, g => g.First());
int checks = 0;
void Check(bool valid, string message) { checks++; if (!valid) throw new Exception(message); }
string AttributeName(CustomAttributeHandle h)
{
    var attr = md.GetCustomAttribute(h);
    if (attr.Constructor.Kind != HandleKind.MemberReference) return "";
    var owner = md.GetMemberReference((MemberReferenceHandle)attr.Constructor).Parent;
    return owner.Kind == HandleKind.TypeReference ? md.GetString(md.GetTypeReference((TypeReferenceHandle)owner).Name) : "";
}
foreach (var type in new[] { "SurvivorCheckButton", "SurvivorJoinButton", "SurvivorAssessmentRuntime", "SurvivorTeamRuntime" })
    Check(types.ContainsKey(type), "Missing compiled registration type: " + type);
foreach (var type in new[] { "SurvivorVestButton", "SurvivorVestModifier", "SurvivorEvents", "SurvivorTeamMenu", "SurvivorJoinTeamButton" })
    Check(!types.ContainsKey(type), "Obsolete Survivor implementation still compiled: " + type);
var resources = md.ManifestResources.Select(h => md.GetString(md.GetManifestResource(h).Name));
Check(resources.Contains("TouMarmo.Resources.Icons.SurvivorAssess.png"), "New icon is missing from DLL resources");
var runtime = md.GetTypeDefinition(types["SurvivorAssessmentRuntime"]);
foreach (var method in new[] { "Meeting", "Round", "End" })
{
    var def = runtime.GetMethods().Select(md.GetMethodDefinition).Single(x => md.GetString(x.Name) == method);
    Check(def.GetCustomAttributes().Any(h => AttributeName(h) == "RegisterEventAttribute"), "Missing event attribute: " + method);
}
var rpcs = new List<uint>();
foreach (var handle in md.MethodDefinitions)
foreach (var attrHandle in md.GetMethodDefinition(handle).GetCustomAttributes())
{
    if (AttributeName(attrHandle) != "MethodRpcAttribute") continue;
    var blob = md.GetBlobReader(md.GetCustomAttribute(attrHandle).Value);
    if (blob.ReadUInt16() == 1) rpcs.Add(blob.ReadUInt32());
}
foreach (uint id in new uint[] { 4900, 4901, 4902, 4903 }) Check(rpcs.Count(x => x == id) == 1, "Missing or conflicting Survivor RPC: " + id);
var options = md.GetTypeDefinition(types["SurvivorOptions"]).GetProperties().Select(h => md.GetString(md.GetPropertyDefinition(h).Name)).ToArray();
foreach (var option in new[] { "CheckCooldown", "ChecksPerRound", "CanJoinImpostors", "CanJoinNeutrals" })
    Check(options.Contains(option), "Missing compiled option: " + option);
foreach (var option in new[] { "VestCooldown", "VestDuration", "MaxVests", "TaskUses", "CheckRange" })
    Check(!options.Contains(option), "Removed Survivor option is still compiled: " + option);
Check(!md.GetTypeDefinition(types["SurvivorCheckButton"]).GetMethods().Any(h => md.GetString(md.GetMethodDefinition(h).Name) == "get_Distance"), "Survivor must inherit the same standard ability distance as Seer");
var root = args[1];
foreach (var file in Directory.GetFiles(Path.Combine(root, "IntegratedTownOfUs/Resources/Locale"), "*.xml"))
{
    var strings = XDocument.Load(file).Descendants("string").Where(x => ((string?)x.Attribute("name")) is "TownOfUsMira.Role.Survivor.TabDescription" or "TownOfUsMira.Role.Survivor.WikiDescription");
    foreach (var text in strings) Check(!text.Value.Contains("vest", StringComparison.OrdinalIgnoreCase) && text.Value.Length < 100, "Long or outdated Survivor description: " + file);
}
bool Calls(string callerType, string callerName, string targetType, string targetName)
{
    var caller = md.GetTypeDefinition(types[callerType]).GetMethods().Select(md.GetMethodDefinition).Single(x => md.GetString(x.Name) == callerName);
    var target = md.GetTypeDefinition(types[targetType]).GetMethods().Single(h => md.GetString(md.GetMethodDefinition(h).Name) == targetName);
    var il = pe.GetMethodBody(caller.RelativeVirtualAddress).GetILBytes();
    var call = new byte[5]; call[0] = 0x28;
    BitConverter.GetBytes(MetadataTokens.GetToken(target)).CopyTo(call, 1);
    if(il.AsSpan().IndexOf(call)>=0)return true;
    call[0]=0x6f; // Instance option getters use callvirt rather than call.
    return il.AsSpan().IndexOf(call)>=0;
}
Check(Calls("HudManagerHelper", "GetRoleNameText", "SurvivorAssessmentRuntime", "MeetingLabel"), "Private meeting label is not connected to the compiled name formatter");
Check(Calls("SurvivorCheckButton", "ClickHandler", "SurvivorAssessmentRuntime", "Check"), "Check button is not connected to the assessment request");
Check(Calls("SurvivorJoinButton", "OnClick", "SurvivorTeamRuntime", "RpcRequest"), "Join meeting button is not connected to the host request");
foreach (var rpc in new[] { "RpcSendImpTeamChat", "RpcSendVampTeamChat" })
{
    Check(Calls("TeamChatPatches", rpc, "SurvivorChatAccess", "MaySend"), "Missing faction sender validation: " + rpc);
    Check(Calls("TeamChatPatches", rpc, "SurvivorChatAccess", "IsMember"), "Missing faction recipient routing: " + rpc);
}
foreach (var rpc in new[] { "RpcSendJailorChat", "RpcSendJaileeChat" })
    Check(!Calls("TeamChatPatches", rpc, "SurvivorChatAccess", "IsMember"), "Survivor faction membership must not grant Jailor/prisoner chat");
var membershipMethod = md.GetTypeDefinition(types["SurvivorChatAccess"]).GetMethods().Single(h => md.GetString(md.GetMethodDefinition(h).Name) == "IsMember");
var membershipCall = new byte[5]; membershipCall[0] = 0x28;
BitConverter.GetBytes(MetadataTokens.GetToken(membershipMethod)).CopyTo(membershipCall, 1);
var factionAvailability = md.MethodDefinitions.Select(md.GetMethodDefinition).Where(m => md.GetString(m.Name).Contains("<RegisterBuiltInChats>") && m.RelativeVirtualAddress != 0)
    .Count(m => pe.GetMethodBody(m.RelativeVirtualAddress).GetILBytes().AsSpan().IndexOf(membershipCall) >= 0);
Check(factionAvailability == 2, "Both native faction-chat availability predicates must use committed membership");
Check(Calls("SurvivorTeamRuntime", "CanChoose", "MarmoSession", "get_GameActive") && !Calls("SurvivorTeamRuntime", "CanChoose", "MarmoSession", "get_InRound"), "Join must remain usable during meetings");
Check(Calls("SurvivorChatAccess", "MaySend", "MarmoSession", "get_GameActive") && !Calls("SurvivorChatAccess", "MaySend", "MarmoSession", "get_InRound"), "Faction chat must not depend on the no-meeting movement guard");
foreach (var type in new[] { "BallisticShieldModifier", "BallisticShieldButton", "BallisticShieldRuntime", "BallisticShieldFeedback", "BallisticShieldState" })
    Check(types.ContainsKey(type), "Missing compiled shield type: " + type);
Check(md.ManifestResources.Any(h => md.GetString(md.GetManifestResource(h).Name) == "TouMarmo.Resources.Icons.BallisticShield.png"), "Ballistic Shield texture missing from DLL");
foreach (uint id in new uint[] { 4904, 4905, 4906, 4907 }) Check(rpcs.Count(x => x == id) == 1, "Missing or conflicting shield RPC: " + id);
var blockMethod = md.GetTypeDefinition(types["BallisticShieldRuntime"]).GetMethods().Single(h => md.GetString(md.GetMethodDefinition(h).Name) == "TryBlockGuess");
var blockCall = new byte[5]; blockCall[0] = 0x28; BitConverter.GetBytes(MetadataTokens.GetToken(blockMethod)).CopyTo(blockCall, 1);
var guessHandlers = md.MethodDefinitions.Select(md.GetMethodDefinition).Where(m => md.GetString(m.Name).Contains("<ClickGuess>g__ClickHandler") && m.RelativeVirtualAddress != 0).ToArray();
Check(guessHandlers.Length == 3, "Unexpected unreviewed meeting guess path");
foreach (var handler in guessHandlers) Check(pe.GetMethodBody(handler.RelativeVirtualAddress).GetILBytes().AsSpan().IndexOf(blockCall) >= 0, "Meeting guess callback bypasses Ballistic Shield");
var shieldRuntime = md.GetTypeDefinition(types["BallisticShieldRuntime"]);
foreach (var method in new[] { "Start", "VotingEnded", "MeetingEnded", "Round", "End" })
{
    var def = shieldRuntime.GetMethods().Select(md.GetMethodDefinition).Single(x => md.GetString(x.Name) == method);
    Check(def.GetCustomAttributes().Any(h => AttributeName(h) == "RegisterEventAttribute"), "Missing shield lifecycle event: " + method);
}
Check(Calls("BallisticShieldButton", "OnClick", "BallisticShieldRuntime", "RpcArmRequest"), "Shield ability is not connected to activation RPC");
var shieldOptions = md.GetTypeDefinition(types["CrewmateModifierOptions"]).GetProperties().Select(h => md.GetString(md.GetPropertyDefinition(h).Name)).Where(n => n.StartsWith("BallisticShield")).Order().ToArray();
Check(shieldOptions.SequenceEqual(new[]{"BallisticShieldAmount","BallisticShieldChance"}), "Only standard spawn count/chance settings may exist");
var shieldModifier = md.GetTypeDefinition(types["BallisticShieldModifier"]);
var hide = shieldModifier.GetMethods().Select(md.GetMethodDefinition).Single(m => md.GetString(m.Name) == "get_HideFromGuessing");
Check(pe.GetMethodBody(hide.RelativeVirtualAddress).GetILBytes().AsSpan().SequenceEqual(new byte[]{0x16,0x2a}), "Ballistic Shield must remain guessable");
var buttonInterfaces = md.GetTypeDefinition(types["BallisticShieldButton"]).GetInterfaceImplementations().Select(h => md.GetInterfaceImplementation(h).Interface);
Check(buttonInterfaces.Any(h => h.Kind == HandleKind.TypeDefinition && md.GetString(md.GetTypeDefinition((TypeDefinitionHandle)h).Name) == "IAurialBypassButton"), "Secret arming must not broadcast Aurial activity");
string ReturnedFaction(string typeName)
{
 var getter=md.GetTypeDefinition(types[typeName]).GetMethods().Select(md.GetMethodDefinition).Single(m=>md.GetString(m.Name)=="get_FactionType");
 var il=pe.GetMethodBody(getter.RelativeVirtualAddress).GetILBytes();
 int value=il[0] switch{>=0x16 and <=0x1e=>il[0]-0x16,0x1f=>(sbyte)il[1],0x20=>BitConverter.ToInt32(il,1),_=>throw new Exception("Unexpected faction getter IL: "+typeName)};
 foreach(var h in md.GetTypeDefinition(types["ModifierFaction"]).GetFields())
 {
  var field=md.GetFieldDefinition(h);if(field.GetDefaultValue().IsNil)continue;
  if(md.GetBlobReader(md.GetConstant(field.GetDefaultValue()).Value).ReadInt32()==value)return md.GetString(field.Name);
 }
 throw new Exception("Unknown faction constant");
}
Check(ReturnedFaction("BaitModifier").StartsWith("Crewmate",StringComparison.Ordinal),"Real compiled Bait must be classified Crew-only");
Check(ReturnedFaction("NoisemakerModifier").StartsWith("Crewmate",StringComparison.Ordinal),"Real compiled Noisemaker must be classified Crew-only");
Check(ReturnedFaction("SatelliteModifier").StartsWith("Universal",StringComparison.Ordinal),"Satellite should remain available to roles without innate body tracking");
Check(ReturnedFaction("SwapModifier")=="Universal","Swap must remain universal for roles without native Swap");
Check(!types.ContainsKey("DoctorDirectMurderPatch"),"Doctor's removed native immortality patch must not remain registered");
Check(!md.GetTypeDefinition(types["DoctorOptions"]).GetProperties().Any(h=>md.GetString(md.GetPropertyDefinition(h).Name)=="Immortal"),"Doctor invulnerability option must not remain in compiled options");
Check(Calls("CustomTouMurderRpcs","RpcMeetingMurder","DoctorRuntime","BlockMeetingAttack"),"Doctor shield must be consulted by the real meeting request");
Check(Calls("CustomTouMurderRpcs","RpcConfirmMeetingMurder","DoctorRuntime","ConsumeBlockedMeetingShot"),"Host confirmation must synchronize blocked Vigilante shot consumption");
Check(Calls("DoctorRuntime","TryBlockShield","DoctorRuntime","RpcBreakShield"),"Blocked Doctor shield must use its synchronized existing break RPC");
Check(Calls("DoctorRuntime","ConsumeBlockedMeetingShot","VigilanteRole","OnBallisticShieldBlock"),"Blocked Vigilante shot must update owner UI limits");
foreach(var (a,b,c,d) in new[]{
 ("TownOfUsTargetButton`1","CanUse","AllianceCombatRuntime","CanTarget"),
 ("SheriffShootButton","OnClick","AllianceCombatRuntime","Blocked"),
 ("OfficerShootButton","OnClick","AllianceCombatRuntime","Blocked"),
 ("DeputyRole","ClickGuess","AllianceCombatRuntime","Blocked"),
 ("DeputyRole","IsExempt","AllianceCombatRuntime","Blocked"),
 ("TownOfUsTargetButton`1","IsTargetValid","AllianceCombatRuntime","CanTarget"),
 ("AllianceCombatRuntime","Murder","AllianceCombatRuntime","Blocked"),
 ("AllianceNativeMurderGuard","Prefix","AllianceCombatRuntime","Blocked"),
 ("AllianceNativeRequestGuard","Prefix","AllianceCombatRuntime","Blocked"),
 ("AllianceVanillaTargetGuard","Prefix","AllianceCombatRuntime","Blocked"),
 ("CustomTouMurderRpcs","FramedIndirect","AllianceCombatRuntime","Blocked"),
 ("ManipulatorRuntime","RpcAttack","AllianceCombatRuntime","Blocked"),
 ("FurasRuntime","RpcAttack","AllianceCombatRuntime","Blocked"),
 ("NecromancerRuntime","RpcAttack","AllianceCombatRuntime","Blocked"),
 ("PelicanRuntime","CanFinishSwallow","AllianceCombatRuntime","Blocked"),
 ("AssassinModifier","IsExempt","AllianceCombatRuntime","Blocked"),
 ("VigilanteRole","IsExempt","AllianceCombatRuntime","Blocked"),
 ("DoomsayerRole","IsExempt","AllianceCombatRuntime","Blocked")
})Check(Calls(a,b,c,d),"Missing compiled safety/startup wiring: "+a+"."+b+" -> "+c+"."+d);
foreach(var name in new[]{"Murder","Click"}){
 var method=md.GetTypeDefinition(types["AllianceCombatRuntime"]).GetMethods().Select(md.GetMethodDefinition).Single(x=>md.GetString(x.Name)==name);
 Check(method.GetCustomAttributes().Any(h=>AttributeName(h)=="RegisterEventAttribute"),"Safety handler not registered with MiraAPI: "+name);
}
if(args.Length>2){
 using var nativeFile=File.OpenRead(args[2]);using var native=new PEReader(nativeFile);var interop=native.GetMetadataReader();
 foreach(var (typeName,methodName) in new[]{("PlayerControl","CheckMurder"),("PlayerControl","MurderPlayer"),("KillButton","SetTarget")}){
  var type=interop.TypeDefinitions.Single(h=>interop.GetString(interop.GetTypeDefinition(h).Name)==typeName);
  var methods=interop.GetTypeDefinition(type).GetMethods().Select(interop.GetMethodDefinition).Where(x=>interop.GetString(x.Name)==methodName).ToArray();
  Check(methods.Length==1,"Native Harmony target absent or ambiguous: "+typeName+"."+methodName);
  Check(methods[0].GetParameters().Select(interop.GetParameter).Any(p=>interop.GetString(p.Name)=="target"),"Native target parameter renamed: "+typeName+"."+methodName);
 }
}
foreach(var (a,b,c,d) in new[]{
 ("ChatPatches","FirstPrefix","RoleEnableCommands","Handle"),
 ("RoleEnableCommands","Handle","RoleCommandSyntax","TryParse"),
 ("RoleEnableCommands","Enable","NativeRoleSettingsBridge","TryPrepare"),
 ("RoleCommandReceiveRefresh","Postfix","RoleEnableCommands","RefreshRows"),
 ("RoleSettingFilterPatches","KeepCollapsedHeader","SettingsCategoryRules","KeepCollapsed")
})Check(Calls(a,b,c,d),"Missing compiled settings/command wiring: "+a+"."+b);
if(args.Length>3){
 using var file=File.OpenRead(args[3]);using var library=new PEReader(file);var api=library.GetMetadataReader();
 var roleMenu=api.TypeDefinitions.Single(h=>api.GetString(api.GetTypeDefinition(h).Name)=="RoleSettingMenuPatches");
 Check(api.GetTypeDefinition(roleMenu).GetProperties().Any(h=>api.GetString(api.GetPropertyDefinition(h).Name)=="RoleGroupHidden"),"Mira fold-state reflection target missing");
 var manager=api.TypeDefinitions.Single(h=>api.GetString(api.GetTypeDefinition(h).Name)=="CustomRoleManager");
 Check(api.GetTypeDefinition(manager).GetMethods().Any(h=>api.GetString(api.GetMethodDefinition(h).Name)=="HandleSyncRoleOptions"),"Mira role-settings receive patch target missing");
 Check(api.TypeDefinitions.Any(h=>api.GetString(api.GetTypeDefinition(h).Name)=="SyncRoleOptionsRpc"),"Native single-role RPC unavailable");
 var extensions=api.TypeDefinitions.Single(h=>api.GetString(api.GetTypeDefinition(h).Name)=="Extensions"&&api.GetString(api.GetTypeDefinition(h).Namespace)=="MiraAPI.Utilities");
 Check(api.GetTypeDefinition(extensions).GetMethods().Any(h=>api.GetString(api.GetMethodDefinition(h).Name)=="GetNetData"),"Mira role serializer reflection target missing");
}
if(args.Length>4){
 using var file=File.OpenRead(args[4]);using var library=new PEReader(file);var reactor=library.GetMetadataReader();
 var rpc=reactor.TypeDefinitions.Single(h=>reactor.GetString(reactor.GetTypeDefinition(h).Name)=="Rpc`1");
 Check(reactor.GetTypeDefinition(rpc).GetProperties().Any(h=>reactor.GetString(reactor.GetPropertyDefinition(h).Name)=="Instance"),"Reactor generic RPC instance property unavailable");
}
Check(Calls("MarmoEvents","KemadaVote","KemadaVoting","Handle"),"Kemada event must invoke the tested random-vote handler");
var kemadaEvent=md.GetTypeDefinition(types["MarmoEvents"]).GetMethods().Select(md.GetMethodDefinition).Single(x=>md.GetString(x.Name)=="KemadaVote");
Check(kemadaEvent.GetCustomAttributes().Any(h=>AttributeName(h)=="RegisterEventAttribute"),"Kemada handler must remain registered with Mira events");
var refreshPatch=md.GetTypeDefinition(types["RoleCommandReceiveRefresh"]);
var refreshAttribute=refreshPatch.GetCustomAttributes().Single(h=>AttributeName(h)=="HarmonyPatch");
var refreshBlob=md.GetBlobReader(md.GetCustomAttribute(refreshAttribute).Value);
Check(refreshBlob.ReadUInt16()==1,"Invalid settings refresh patch attribute");
Check(refreshBlob.ReadSerializedString()?.Split(',')[0]=="LobbyInfoPane" && refreshBlob.ReadSerializedString()=="RefreshPane",
 "Settings refresh must not initialize managed CustomRoleManager at plugin startup");
Console.WriteLine($"PASS {checks} compiled DLL resource, registration, option, RPC and localization wiring checks");
