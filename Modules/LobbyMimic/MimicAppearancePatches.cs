using System.Reflection;
using MiraAPI.Utilities;
using TownOfUs.Roles.Crewmate;
using TownOfUs.Roles.Neutral;
using HarmonyLib;
using TownOfUs.Utilities.Appearances;
namespace TouMarmo.Modules.LobbyMimic;

internal static class GhostWearables
{
    internal const string Hat="hat_NoHat",Skin="skin_None",Visor="visor_EmptyVisor";
    internal static bool Hidden(NetworkedPlayerInfo? data) =>
        data && data!.Role is HaunterRole or SpectreRole && !LobbyBehaviour.Instance;
    internal static void Clear(NetworkedPlayerInfo.PlayerOutfit outfit)
    {
        outfit.HatId=Hat;outfit.SkinId=Skin;outfit.VisorId=Visor;
    }
    internal static void OnAssigned(PlayerControl player)
    {
        if(!player||!player.Data||!player.cosmetics)return;
        var color=player.Data.DefaultOutfit.ColorId;
        player.RawSetHat(Hat,color);
        player.RawSetSkin(Skin,color);
        player.RawSetVisor(Visor,color);
    }

    internal static void Apply(PlayerControl player,ref VisualAppearance appearance)
    {
        var bare=player && Hidden(player.Data);
        var target=MimicRuntime.Locked(player)?MimicRuntime.Session.Target:null;
        if(!bare && target==null)return;
        var copy=new VisualAppearance(appearance,appearance.AppearanceType){NamePlateId=appearance.NamePlateId};
        if(target!=null)MimicRuntime.Write(copy,target);
        if(bare)
        {
            Clear(copy);
            if(appearance.AppearanceType==TownOfUsAppearances.PlayerOnly)
            {
                copy.PetId=appearance.PetId;
                copy.PlayerName=appearance.PlayerName;
            }
        }
        appearance=copy;
    }
}
[HarmonyPatch]
public static class MimicAppearance
{
    public static IEnumerable<MethodBase> TargetMethods() => new[]{"GetDefaultAppearance","GetDefaultModifiedAppearance","GetAppearance"}
        .Select(n=>AccessTools.Method(typeof(AppearanceExtensions),n));
    [HarmonyPostfix,HarmonyPriority(Priority.Last)]
    public static void Postfix(PlayerControl __0,ref VisualAppearance __result)
    {
        GhostWearables.Apply(__0,ref __result);
    }
}
[HarmonyPatch(typeof(AppearanceExtensions),nameof(AppearanceExtensions.RawSetAppearance),new[]{typeof(PlayerControl),typeof(VisualAppearance)})]
public static class MimicRawAppearance
{
    [HarmonyPrefix]
    public static void Prefix(PlayerControl player,ref VisualAppearance appearance)
    {
        GhostWearables.Apply(player,ref appearance);
    }
}

// Keep real network identities/default names intact: spectator assignment and
// role mechanics can key off those. Only UI consumes a temporary outfit copy.
public static class MimicUiAppearance
{
    private static int nextScope,bareDepth;
    private static readonly Dictionary<int,(NetworkedPlayerInfo.PlayerOutfit Outfit,OutfitSnapshot Saved,bool Bare)> scopes=new();
    public static NetworkedPlayerInfo.PlayerOutfit Copy(NetworkedPlayerInfo.PlayerOutfit outfit)
    {
        if(!MimicRuntime.Active || MimicRuntime.Session.Target is not { } target) return outfit;
        var copy=new VisualAppearance(outfit,TownOfUsAppearances.Default);
        MimicRuntime.Write(copy,target);if(bareDepth>0)GhostWearables.Clear(copy);return copy;
    }
    public static int Push(NetworkedPlayerInfo data)
    {
        if(!data)return 0;
        var bare=GhostWearables.Hidden(data);
        var target=MimicRuntime.Locked(data.Object)?MimicRuntime.Session.Target:null;
        if(!bare && target==null)return 0;
        var id=++nextScope;
        scopes.Add(id,(data.DefaultOutfit,MimicRuntime.Read(data.DefaultOutfit),bare));
        if(target!=null)MimicRuntime.Write(data.DefaultOutfit,target);
        if(bare){GhostWearables.Clear(data.DefaultOutfit);bareDepth++;}
        return id;
    }
    public static void Pop(int id)
    {
        if(!scopes.Remove(id,out var entry))return;
        if(entry.Bare)bareDepth--;
        MimicRuntime.Write(entry.Outfit,entry.Saved);
    }
    public static void Name(ref string name)
    {
        var originalName=name;
        if(MimicRuntime.Active && MimicRuntime.Session.Target is { } target &&
            MimicRuntime.Session.Originals.Values.Any(o=>o.Name.Equals(originalName,StringComparison.Ordinal))) name=target.Name;
    }
}
[HarmonyPatch(typeof(PoolablePlayer),nameof(PoolablePlayer.UpdateFromPlayerOutfit))]
public static class MimicAvatar
{
    [HarmonyPrefix] public static void Prefix(ref NetworkedPlayerInfo.PlayerOutfit __0) => __0=MimicUiAppearance.Copy(__0);
}
[HarmonyPatch]
public static class MimicUiCosmetics
{
    public static IEnumerable<MethodBase> TargetMethods() => new[]{typeof(PlayerVoteArea),typeof(ChatBubble)}
        .Select(t=>AccessTools.Method(t,"SetCosmetics"));
    [HarmonyPrefix] public static void Prefix(NetworkedPlayerInfo __0,out int __state) => __state=MimicUiAppearance.Push(__0);
    [HarmonyFinalizer] public static Exception? Finalizer(int __state,Exception? __exception)
    {MimicUiAppearance.Pop(__state);return __exception;}
}
[HarmonyPatch]
public static class MimicUiNames
{
    public static IEnumerable<MethodBase> TargetMethods() => new[]{typeof(PoolablePlayer),typeof(ChatBubble)}
        .SelectMany(t=>t.GetMethods(BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.DeclaredOnly))
        .Where(m=>m.Name=="SetName" && m.GetParameters().FirstOrDefault()?.ParameterType==typeof(string));
    [HarmonyPrefix] public static void Prefix(ref string __0) => MimicUiAppearance.Name(ref __0);
}

[HarmonyPatch]
public static class MimicCosmeticLock
{
    private static readonly Lazy<bool> installed = new(() =>
    {
        try
        {
            new Harmony(TouMarmoPlugin.PluginId + ".mimic").CreateClassProcessor(typeof(MimicCosmeticLock)).Patch();
            return true;
        }
        catch (Exception error)
        {
            Error($"[MTOU Mimic] Could not initialize the cosmetic lock: {error}");
            return false;
        }
    });

    internal static bool EnsureInstalled() => installed.Value;

    public static IEnumerable<MethodBase> TargetMethods() => typeof(PlayerControl)
        .GetMethods(BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.DeclaredOnly)
        .Where(m=>new[]{"SetName","SetColor","SetHat","SetSkin","SetVisor","SetPet","SetNamePlate"}.Contains(m.Name));
    [HarmonyPrefix,HarmonyPriority(Priority.First)]
    public static bool Prefix(PlayerControl __instance) => !MimicRuntime.Locked(__instance);
}
[HarmonyPatch]
public static class MimicWardrobeLock
{
    public static IEnumerable<MethodBase> TargetMethods() => new[]{typeof(HatsTab),typeof(SkinsTab),typeof(VisorsTab),typeof(PetsTab),typeof(NameplatesTab),typeof(PlayerTab)}
        .Select(t=>AccessTools.Method(t,"ClickEquip")).Where(m=>m!=null).Cast<MethodBase>()
        .Append(AccessTools.Method(typeof(PlayerTab),nameof(PlayerTab.SelectColor)));
    [HarmonyPrefix,HarmonyPriority(Priority.First)] public static bool Prefix()=>!MimicRuntime.Active;
}
