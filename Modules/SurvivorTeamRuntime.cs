using TownOfUs.Modules;
using AmongUs.GameOptions;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using Reactor.Networking.Attributes;
using Reactor.Networking.Rpc;
using TownOfUs;
using TownOfUs.Roles;
using TownOfUs.Roles.Neutral;
using UnityEngine;
namespace TouMarmo.Modules;
public static class SurvivorTeamRuntime
{
    private sealed record Pledge(byte Target,bool Impostors,byte Chat);
    private static readonly Dictionary<byte,Pledge> pledges=new();
    public static bool Joined(PlayerControl? p)=>p&&pledges.ContainsKey(p!.PlayerId);
    public static bool JoinedImpostors(PlayerControl? p)=>p&&pledges.TryGetValue(p!.PlayerId,out var team)&&team.Impostors;
    // Only faction channels can be inherited. Jailor/jailee (10/20), Lovers
    // and role-specific private chats are never derived from the chosen player.
    public static bool HasFactionChat(PlayerControl? p,int priority)=>MarmoSession.Alive(p)&&p!.Data.Role is SurvivorRole&&
        (priority is SurvivorChatAccess.Impostors or SurvivorChatAccess.Vampires)&&
        pledges.TryGetValue(p.PlayerId,out var team)&&team.Chat==priority;
    public static bool Candidate(PlayerControl? p)=>MarmoSession.Alive(p)&&
        (p!.IsImpostorAligned() && SurvivorAssessmentRuntime.Options.CanJoinImpostors ||
            !p!.IsImpostorAligned() && SurvivorAssessmentRuntime.Options.CanJoinNeutrals && p!.Data.Role is ITownOfUsRole role &&
            role.Team==MiraAPI.Roles.ModdedRoleTeams.Custom &&
            (role.RoleAlignment is RoleAlignment.NeutralKilling or RoleAlignment.NeutralEvil or RoleAlignment.NeutralOutlier || p.Data.Role is TouMarmo.Roles.GravediggerRole or TouMarmo.Roles.LoanSharkRole) &&
            p.Data.Role is not ChefRole and not MercenaryRole);
    public static bool CanChoose(PlayerControl p)=>MarmoSession.GameActive&&MarmoSession.Alive(p)&&p.Data.Role is SurvivorRole&&!Joined(p);
    public static IEnumerable<PlayerControl> Candidates()=>PlayerControl.AllPlayerControls.ToArray().Where(Candidate);
    public static string TeamName(PlayerControl p)=>p.IsImpostorAligned()?"Impostors":MiscUtils.GetParsedRoleAlignment(p.Data.Role.GetRoleAlignment());
    [MethodRpc(4900,LocalHandling=RpcLocalHandling.Before)]
    public static void RpcRequest(PlayerControl owner,byte target)
    {
        if(!MarmoSession.IsHost||!SurvivorAssessmentRuntime.CanJoin(owner,MarmoSession.Player(target)))return;
        var member=MarmoSession.Player(target)!;
        var impostors=member.IsImpostorAligned();
        var chat=impostors?SurvivorChatAccess.Impostors:member.Data.Role is VampireRole?SurvivorChatAccess.Vampires:0;
        RpcJoin(PlayerControl.LocalPlayer,owner.PlayerId,target,impostors,(byte)chat);
    }
    [MethodRpc(4901,LocalHandling=RpcLocalHandling.Before)]
    public static void RpcJoin(PlayerControl host,byte owner,byte target,bool impostors,byte chat)
    {
        var p=MarmoSession.Player(owner);var member=MarmoSession.Player(target);
        // The host has already checked the meeting, discovered target and
        // eligibility. Peers must apply its decision even if their meeting UI
        // has not reached the same frame yet.
        if(!host||!host.IsHost()||!p||p!.Data?.Role is not SurvivorRole||Joined(p)||!member||owner==target)return;
        if(impostors?chat!=SurvivorChatAccess.Impostors:chat is not (0 or SurvivorChatAccess.Vampires))return;
        pledges[owner]=new(target,impostors,chat);
        p!.Data.Role.TeamType=impostors?RoleTeamTypes.Impostor:RoleTeamTypes.Crewmate;
        if(p.AmOwner)MarmoSession.Notify(impostors?"You joined the Impostors.":"You joined the checked player's team.");
    }
    public static bool DidWin(PlayerControl p,GameOverReason reason)
    {
        if(!p||!p.Data||p.HasDied()||p.Data.Disconnected)return false;
        if(!pledges.TryGetValue(p.PlayerId,out var team))return true;
        if(team.Impostors)return reason is GameOverReason.ImpostorsByKill or GameOverReason.ImpostorsByVote or GameOverReason.ImpostorsBySabotage or GameOverReason.CrewmateDisconnect;
        var member=MarmoSession.Player(team.Target);
        if(!member||member!.Data.Disconnected)return false;
        var role=member.GetRoleWhenAlive();
        return role is not SurvivorRole&&role.DidWin(reason);
    }
    public static void Remove(byte id)=>pledges.Remove(id);
    [RegisterEvent] public static void Round(RoundStartEvent e){if(e.TriggeredByIntro)pledges.Clear();}
    public static void Clear()=>pledges.Clear();
}
