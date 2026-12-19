using HarmonyLib;
using MiraAPI.Patches.Options;
using MiraAPI.Roles;
using TownOfUs.Modules.DraftMode;
using TownOfUs.Roles;
using UnityEngine;

namespace TouMarmo.Modules.Settings;

public static class RoleEnableCommands
{
    public static bool Handle(ChatController chat,string text)
    {
        if(!RoleCommandSyntax.Recognizes(text))return false;
        string result;
        if(!AmongUsClient.Instance||!AmongUsClient.Instance.AmHost)result="Only the lobby host can enable roles.";
        else if(!LobbyBehaviour.Instance||MarmoSession.GameActive)result="Role commands are only available in the lobby.";
        else if(DraftManager.IsDraftActive || DraftApplier.PendingDraftStates.Count > 0||
            GameStartManager.Instance&&GameStartManager.Instance.startState==GameStartManager.StartingStates.Countdown)
            result="Wait until the draft or countdown is cancelled before changing roles.";
        else if(!RoleCommandSyntax.TryParse(text,out var request,out var error))result=error;
        else result=Enable(request);
        MiscUtils.AddSystemChat(PlayerControl.LocalPlayer.Data,"<color=#8BFDFD>System</color>",result);
        chat.freeChatField.Clear();chat.quickChatMenu.Clear();chat.quickChatField.Clear();chat.UpdateChatMode();
        return true;
    }
    private static string Enable(RoleEnableRequest request)
    {
        string key=RoleCommandSyntax.Key(request.Name);
        if(key.Length==0)return "Role not found. Use its full name.";
        var matches=CustomRoleManager.AllRoles.Where(r=>r is ICustomRole c&&!c.Configuration.HideSettings&&
            CustomRoleUtils.CanSpawnOnCurrentMode(r)&&Aliases(r).Any(n=>RoleCommandSyntax.Key(n)==key)).ToArray();
        if(matches.Length==0)return "Role not found or unavailable in this game mode. Use its full name.";
        if(matches.Length>1)return "More than one role matches that name. Use the full role name.";
        var role=matches[0];var custom=(ICustomRole)role;
        if(custom.Configuration.MaxRoleCount<1)return "This role cannot be enabled directly.";
        if(request.Count>custom.Configuration.MaxRoleCount)return $"Maximum count for {role.GetRoleName()} is {custom.Configuration.MaxRoleCount}.";
        if(!custom.Configuration.CanModifyChance&&request.Chance!=custom.Configuration.DefaultChance)
            return "This role has a fixed spawn chance.";
        if(!NativeRoleSettingsBridge.TryPrepare(out var sync))return "Role synchronization is unavailable. No settings were changed.";
        int oldCount=custom.GetCount()??0,oldChance=custom.GetChance()??0;
        try
        {
            custom.SetCount(request.Count);
            if(custom.Configuration.CanModifyChance)custom.SetChance(request.Chance);
            if(custom.GetCount()!=request.Count||custom.GetChance()!=request.Chance)
                throw new InvalidOperationException("MiraAPI did not retain the requested role settings.");
            // Same native role-settings RPC and serializer as the settings UI.
            sync!(custom);
        }
        catch(Exception exception)
        {
            Error($"[RoleCommand] Could not update/synchronize role {(ushort)role.Role}: {exception}");
            try
            {
                custom.SetCount(oldCount);if(custom.Configuration.CanModifyChance)custom.SetChance(oldChance);
                sync!(custom);
            }
            catch(Exception restore)
            {
                Error($"[RoleCommand] Settings rollback sync failed: {restore}");
                return "Could not enable or restore the role settings. Check the settings and log before starting.";
            }
            return "Could not enable the role. Previous settings were restored; see the log.";
        }
        GameOptionsManager.Instance.GameHostOptions=GameOptionsManager.Instance.CurrentGameOptions;
        DraftRolePool.ClearCaches();RefreshRows();
        if(LobbyInfoPane.Instance)LobbyInfoPane.Instance.RefreshPane();
        return $"Enabled {role.GetRoleName()}: {request.Count} player(s), {request.Chance}%.";
    }
    private static IEnumerable<string> Aliases(RoleBehaviour role)
    {
        yield return (role.GetRoleName()??"").WithoutRichText();
        yield return (role.NiceName??"").WithoutRichText();
        if(role is ITownOfUsRole tou)yield return tou.IdPart;
        var type=role.GetType().Name;yield return type.EndsWith("Role",StringComparison.Ordinal)?type[..^4]:type;
    }
    public static void RefreshRows()
    {
        var menu=GameSettingMenu.Instance?GameSettingMenu.Instance.RoleSettingsTab:null;
        if(!menu)return;
        foreach(var row in menu!.GetComponentsInChildren<RoleOptionSetting>(true))
            if(row&&row.Role)row.UpdateValuesAndText(GameOptionsManager.Instance.CurrentGameOptions.RoleOptions);
    }
}

// Mira refreshes this native pane after applying received role settings.
// Do not patch CustomRoleManager's static methods at plugin load: IL2CPP's
// patch resolver runs its initializer before RoleManager exists and poisons it.
[HarmonyPatch(typeof(LobbyInfoPane), nameof(LobbyInfoPane.RefreshPane))]
public static class RoleCommandReceiveRefresh
{
    [HarmonyPostfix] public static void Postfix(){DraftRolePool.ClearCaches();RoleEnableCommands.RefreshRows();}
}
