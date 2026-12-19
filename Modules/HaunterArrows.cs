using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using TownOfUs.Modifiers;
using TownOfUs.Options.Roles.Crewmate;
using TownOfUs.Roles.Crewmate;
namespace TouMarmo.Modules;
public static class HaunterArrows
{
    private static readonly Dictionary<byte,float> next=new();
    public static bool Ready(HaunterRole role)=>role.Player&&role.Player.Data&&role.GhostActive&&
        !MeetingHud.Instance&&!role.Player.Data.Disconnected&&
        role.Player.Data.Tasks.ToArray().Count(t=>t.Complete)>=(int)OptionGroupSingleton<HaunterOptions>.Instance.TasksRequiredForArrows;
    public static void Update(HaunterRole role)
    {
        if(!role.Player)return;
        var id=role.Player.PlayerId;
        if(next.GetValueOrDefault(id)>UnityEngine.Time.time)return;
        next[id]=UnityEngine.Time.time+.25f;
        var local=PlayerControl.LocalPlayer;
        if(!local||!Ready(role))return;
        var opt=OptionGroupSingleton<HaunterOptions>.Instance;
        if(local==role.Player && opt.SeesImpostorArrows)
            foreach(var p in PlayerControl.AllPlayerControls)
                if(MarmoSession.Alive(p)&&p.IsImpostorAligned())Add(p,local,role);
        if(local!=role.Player && MarmoSession.Alive(local)&&local.IsImpostorAligned()&&opt.ImpostorsSeeArrow)
            Add(role.Player,local,role);
    }
    private static void Add(PlayerControl target,PlayerControl observer,HaunterRole role)
    {
        if(!target.GetModifiers<HaunterDirectedArrow>().Any(a=>a.Haunter==role.Player&&a.Owner==observer))
            target.AddModifier<HaunterDirectedArrow>(observer,role.Player);
    }
    public static void Remove(PlayerControl p)
    {
        next.Remove(p.PlayerId);
        foreach(var target in PlayerControl.AllPlayerControls)
            foreach(var arrow in target.GetModifiers<HaunterDirectedArrow>().Where(a=>a.Haunter==p).ToArray())
                target.RemoveModifier(arrow);
    }
}
public sealed class HaunterDirectedArrow(PlayerControl observer,PlayerControl haunter)
    : ArrowTargetModifier(observer,TownOfUs.TownOfUsColors.Haunter,.1f)
{
    public PlayerControl Haunter {get;}=haunter;
    public override string ModifierName=>"Haunter Arrow";
    private bool Visible()
    {
        if(!Player||!Owner||!Owner.AmOwner||!Haunter||Haunter.Data?.Role is not HaunterRole role||!HaunterArrows.Ready(role))return false;
        var opts=OptionGroupSingleton<HaunterOptions>.Instance;
        return Owner==Haunter ? opts.SeesImpostorArrows&&MarmoSession.Alive(Player)&&Player.IsImpostorAligned() :
            opts.ImpostorsSeeArrow&&MarmoSession.Alive(Owner)&&Owner.IsImpostorAligned();
    }
    public override void OnActivate(){if(Visible())base.OnActivate();}
    public override void FixedUpdate()
    {
        if(!Visible()){ModifierComponent!.RemoveModifier(this);return;}
        if(!Arrow)base.OnActivate();
        base.FixedUpdate();
    }
}
