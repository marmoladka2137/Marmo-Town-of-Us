global using TouMarmo.Modules;
global using TouMarmo.Roles;
global using TouMarmo.Buttons;
global using UnityEngine;
global using TouMarmo.Modifiers;
global using TouMarmo.Options;
global using TouMarmo.Assets;

namespace UnityEngine
{
    public record struct Color(float R,float G,float B,float A);
    public record struct Color32(byte R,byte G,byte B,byte A)
    {
        public static implicit operator Color(Color32 c)=>new(c.R/255f,c.G/255f,c.B/255f,c.A/255f);
    }
    public class Sprite:Obj;
    public class Obj { public static implicit operator bool(Obj? value) => value != null; }
    public static class Time { public static float time, fixedDeltaTime=.1f; public static float realtimeSinceStartup => time; }
}
public class LoadableAsset<T> where T:new(){public T LoadAsset()=>new();}
public static class TmpSpriteUtils { public static object CreateSpriteAsset(Sprite sprite,string name,float scale)=>new(); }
namespace TouMarmo.Assets { public static class SupportRoleAssets { public static LoadableAsset<Sprite> Overtime=new(); } }
namespace TouMarmo.Options
{
    public class Number(float value){public float Value=value;}
    public class UniversalModifiersOptions
    {
        public Number OvertimeChance=new(100),OvertimeAmount=new(1),OvertimePerMeeting=new(5),OvertimeMaximum=new(30);
    }
}
namespace TownOfUs.Roles.Other { public class SpectatorRole:RoleBehaviour{} }
namespace TownOfUs.Modifiers
{
    public enum ModifierFaction { UniversalPassive }
    public record ModifierUiConfiguration(Color Color,object Sprite);
}
namespace TownOfUs.Modifiers.Game
{
    public abstract class TouGameModifier
    {
        public PlayerControl Player=null!;
        public abstract string IdPrefix {get;}
        public abstract string IdPart {get;}
        public abstract string ModifierNameLocale {get;}
        public abstract string ModifierMedDescriptionLocale {get;}
        public abstract string ModifierWikiDescriptionLocale {get;}
        public abstract LoadableAsset<Sprite>? ModifierIcon {get;}
        public abstract ModifierUiConfiguration Configuration {get;}
        public abstract ModifierFaction FactionType {get;}
        public abstract bool PreventsOtherModifiers {get;}
        public abstract Color FreeplayFileColor {get;}
        public abstract bool IsModifierValidOn(RoleBehaviour role);
        public abstract int GetAssignmentChance();
        public abstract int GetAmountPerGame();
        public abstract string GetDescription();
        public abstract void FixedUpdate();
    }
}
public class MeetingHud:Obj { public static MeetingHud? Instance; }
public class ExileController:Obj { public static ExileController? Instance; }
namespace MiraAPI.Modifiers{public static class ModifierExtensions{public static T? GetModifier<T>(this PlayerControl p) where T:class=>p.Overtime as T;}}
namespace MiraAPI.GameOptions { public static class OptionGroupSingleton<T> where T:new(){public static T Instance=new();} }
namespace TownOfUs.Options {public class VanillaTweakOptions{public bool CanPauseCooldown;}}
namespace MiraAPI.Hud
{
    public class CustomActionButton
    {
        public float Timer;
        public bool EffectActive, TimerPaused, Active = true;
        public bool Enabled(RoleBehaviour role)=>Active;
        public void SetTimer(float time)=>Timer=time;
    }
    public static class CustomButtonManager{ public static readonly List<CustomActionButton> Buttons=new(); }
    public static class CustomButtonSingleton<T> where T:CustomActionButton,new(){public static readonly T Instance=new();}
}
public class RoleBehaviour:Obj{public bool CanUseKillButton=true;}
public class PlayerInfo:Obj{public RoleBehaviour Role=new();public bool IsDead,Disconnected;}
public class PlayerControl:Obj
{
    public static PlayerControl? LocalPlayer;
    public byte PlayerId;
    public PlayerInfo Data=new();
    public bool AmOwner,inVent;
    public float killTimer; public OvertimeModifier? Overtime;
    public int NativeSets;
    public void SetKillTimer(float t){killTimer=t;NativeSets++;}
}
namespace TouMarmo.Roles { public class MechanicRole:RoleBehaviour{} public class LoanSharkRole:RoleBehaviour{} public class BanditRole:RoleBehaviour{} public class DoctorRole:RoleBehaviour{} public class ExorcistRole:RoleBehaviour{} public class FurasRole:RoleBehaviour{} public class NecromancerRole:RoleBehaviour{} public class SweetsRole:RoleBehaviour{} public class GravediggerRole:RoleBehaviour{} public class PapetirRole:RoleBehaviour{} public class PelicanRole:RoleBehaviour{} public class ManipulatorRole:RoleBehaviour{} public class DictatorRole:RoleBehaviour{} public class CowboyRole:RoleBehaviour{} public class EnigmaRole:RoleBehaviour{} }
namespace TownOfUs.Roles.Crewmate { public class PlumberRole:RoleBehaviour{} public class SentryRole:RoleBehaviour{} }
namespace TownOfUs.Roles.Neutral { public class SurvivorRole:RoleBehaviour{} }
namespace TouMarmo.Buttons { public class MechanicTuneUpButton:MiraAPI.Hud.CustomActionButton{} public class LoanSharkLoanButton:MiraAPI.Hud.CustomActionButton{} public class PapetirCreateButton:MiraAPI.Hud.CustomActionButton{} public class PelicanSwallowButton:MiraAPI.Hud.CustomActionButton{} public class GravediggerBuryButton:MiraAPI.Hud.CustomActionButton{} public class ExorcistPrayerButton:MiraAPI.Hud.CustomActionButton{} public class FurasAttackButton:MiraAPI.Hud.CustomActionButton{} public class NecromancerControlButton:MiraAPI.Hud.CustomActionButton{} public class NecromancerCorpseKillButton:MiraAPI.Hud.CustomActionButton{} public class ManipulateButton:MiraAPI.Hud.CustomActionButton{} public class SweetsAbilityButton:MiraAPI.Hud.CustomActionButton{} public class SentryPlayerCameraButton:MiraAPI.Hud.CustomActionButton{} public class SurvivorCheckButton:MiraAPI.Hud.CustomActionButton{} public class CowboyShootButton:MiraAPI.Hud.CustomActionButton{} public class SelfDestructButton:MiraAPI.Hud.CustomActionButton{} public class DictatorStealButton:MiraAPI.Hud.CustomActionButton{} public class EnigmaInspectButton:MiraAPI.Hud.CustomActionButton{} }
namespace TouMarmo.Modules
{
    public static class DelayedRoleActions{public static bool Active(PlayerControl p)=>false;}
    public static class MarmoSession { public static bool InRound=true; public static bool Alive(PlayerControl? p)=>p!=null&&!p.Data.IsDead&&!p.Data.Disconnected; }
    public sealed class ReadyState { public float ReadyAt,DragReadyAt,PlaceReadyAt,KillReadyAt,KillAt; }
    public static class TestDeadlines
    {
        private static readonly Dictionary<(string, byte),ReadyState> values=new();
        public static ReadyState For(string kind, byte id)
        {
            if(!values.TryGetValue((kind,id),out var s)) values[(kind,id)]=s=new();
            return s;
        }
        public static void Reduce(string kind, byte id,float s) {var d=For(kind,id);d.ReadyAt=OvertimeRules.ReduceDeadline(d.ReadyAt,Time.time,s);}
    }
    public static class SupportRoleRuntime {public static bool RoundClosed; public static readonly Dictionary<byte,int> Progress=new();public static int OvertimeMeetings(byte id)=>Progress.GetValueOrDefault(id);public static void ReduceCooldown(PlayerControl p,float amount)=>TestDeadlines.Reduce("Support",p.PlayerId,amount);}
    public static class BanditRuntime{public static ReadyState For(PlayerControl p)=>TestDeadlines.For("Bandit",p.PlayerId);}
    public static class DoctorRuntime{public static ReadyState For(PlayerControl p)=>TestDeadlines.For("Doctor",p.PlayerId);}
    public static class ExorcistRuntime{public static ReadyState For(PlayerControl p)=>TestDeadlines.For("Exorcist",p.PlayerId);}
    public static class FurasRuntime{public static ReadyState For(PlayerControl p)=>TestDeadlines.For("Furas",p.PlayerId);}
    public static class NecromancerRuntime{public static ReadyState For(PlayerControl p)=>TestDeadlines.For("Necromancer",p.PlayerId);}
    public static class SweetsRuntime{public static ReadyState For(PlayerControl p)=>TestDeadlines.For("Sweets",p.PlayerId);}
    public static class DictatorRuntime{public static int Used(byte p)=>1;public static void ReduceCooldown(byte p,float s)=>TestDeadlines.Reduce("Dictator",p,s);}
    public static class SurvivorAssessmentRuntime{public static void ReduceCooldown(byte p,float s)=>TestDeadlines.Reduce("Survivor",p,s);}
    public static class EnigmaRuntime{public static bool Local=true;public static float Ready;public static void ReduceCooldown(PlayerControl p,float s){TestDeadlines.Reduce("Enigma",p.PlayerId,s);if(p.AmOwner)Ready=OvertimeRules.ReduceDeadline(Ready,Time.time,s);}}
}
namespace TouMarmo.Modules.Gravedigger { public static class GravediggerRuntime{public static ReadyState For(PlayerControl p)=>TestDeadlines.For("Gravedigger",p.PlayerId);} }
namespace TouMarmo.Modules.Papetir{public static class PapetirRuntime{public static void ReduceCooldown(byte p,float s)=>TestDeadlines.Reduce("Papetir",p,s);}}
namespace TouMarmo.Modules.Pelican{public static class PelicanRuntime{public static void ReduceCooldown(byte p,float s)=>TestDeadlines.Reduce("Pelican",p,s);}}
namespace TouMarmo.Modules.Manipulator{public static class ManipulatorRuntime{public static void ReduceCooldown(byte p,float s)=>TestDeadlines.Reduce("Manipulator",p,s);}}
namespace TouMarmo.Modules.Sentry{public static class PlayerCameraRuntime{public static void ReduceCooldown(byte p,float s)=>TestDeadlines.Reduce("Sentry",p,s);}}
namespace TouMarmo.Modules.Western{public static class WesternRuntime{public static bool IsAiming;public static bool Aiming(PlayerControl p)=>IsAiming;public static void ReduceCooldown(byte p,float s)=>TestDeadlines.Reduce("Western",p,s);}}
namespace TownOfUs.Modules.Plumber{ public static class PlumberNailRuntime{public static void ReduceCooldown(byte p,float s)=>TestDeadlines.Reduce("Plumber",p,s);} }

namespace TownOfUs.Roles.Impostor { public class BomberRole:RoleBehaviour{} }
namespace TownOfUs.Buttons.Impostor { public class BomberPlantButton:MiraAPI.Hud.CustomActionButton{} }
