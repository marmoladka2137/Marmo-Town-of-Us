global using UnityEngine;
namespace UnityEngine{
 public class Object{public static implicit operator bool(Object? x)=>x is not null;}
 public class GameObject:Object{public bool activeSelf=true;public void SetActive(bool active)=>activeSelf=active;}
 public class Transform:Object{public Transform? parent;public Vector3 localScale=Vector3.one,localPosition;public Vector3 lossyScale=>parent is null?localScale:Vector3.Scale(localScale,parent.lossyScale);}
 public class RectTransform:Transform{public enum Axis{Horizontal,Vertical}public int Resizes;public Rect rect=>new(sizeDelta.x,sizeDelta.y);public Vector2 pivot,sizeDelta;public void SetSizeWithCurrentAnchors(Axis axis,float value){Resizes++;if(axis==Axis.Horizontal)sizeDelta.x=value;else sizeDelta.y=value;}}
 public struct Rect(float width,float height){public float width=width,height=height;}
 public struct Vector2(float x,float y){public float x=x,y=y;}
 public struct Vector3(float x,float y,float z){public float x=x,y=y,z=z;public static Vector3 one=>new(1,1,1);public static Vector3 Scale(Vector3 a,Vector3 b)=>new(a.x*b.x,a.y*b.y,a.z*b.z);}
 public struct Color{}public struct Color32(byte r,byte g,byte b,byte a){public static implicit operator Color(Color32 c)=>new();}
 public class Sprite{public string name="";}
 public class SpriteRenderer:Object{public GameObject gameObject=new();}
 public static class Mathf{public static float Abs(float x)=>Math.Abs(x);public static float Min(float a,float b)=>Math.Min(a,b);public static float Max(float a,float b)=>Math.Max(a,b);public static int Max(int a,int b)=>Math.Max(a,b);}
 public static class Time{public static float time=100;}
}
namespace TMPro{
 public class Font:UnityEngine.Object{}
 public enum FontStyles{Normal,Bold}public enum FontWeight{Regular,Bold}public enum TextOverflowModes{Overflow,Truncate}public enum TextAlignmentOptions{Center,Left}
 public class TextMeshPro:UnityEngine.Object{public string text="";public GameObject gameObject=new();public RectTransform rectTransform=new();public Transform transform=>rectTransform;public Font font=new();public FontStyles fontStyle;public FontWeight fontWeight;public bool enableAutoSizing,enableWordWrapping;public float fontSize=3,fontSizeMin=1,fontSizeMax=3;public int maxVisibleLines=99;public TextOverflowModes overflowMode;public TextAlignmentOptions alignment;}
}
public class BaseKeybind{public string Key="";}
public static class Keybinds{public static BaseKeybind PrimaryAction=new(){Key="Q"},SecondaryAction=new(){Key="F"},VentAction=new(){Key="V"};}
public class LoadableAsset<T>where T:new(){public T Asset=new();public T LoadAsset()=>Asset;}
public class RoleBehaviour:UnityEngine.Object{}
public class Info:UnityEngine.Object{public RoleBehaviour Role=new();}
public class PlayerControl:UnityEngine.Object{public static PlayerControl LocalPlayer=new();public Info Data=new();public bool moveable=true,Dead;}
public class DeadBody:UnityEngine.Object{public byte ParentId=2;}
public class MeetingHud:UnityEngine.Object{public static MeetingHud? Instance;}
public class Minigame:UnityEngine.Object{public static Minigame? Instance;}
public class Chat{public bool IsOpenOrOpening;}
public class HudManager:UnityEngine.Object{public static HudManager Instance=new();public Chat Chat=new();}
public class ActionButton:UnityEngine.Object{public GameObject gameObject=new();public TMPro.TextMeshPro cooldownTimerText=new(),buttonLabelText=new(),usesRemainingText=new();public SpriteRenderer usesRemainingSprite=new();public Sprite? sprite;public float Displayed;public void SetCooldownFormat(float remaining,float duration,string format){Displayed=remaining;cooldownTimerText.text=remaining.ToString(format,System.Globalization.CultureInfo.InvariantCulture);cooldownTimerText.gameObject.SetActive(remaining>0);}public void SetUsesRemaining(int n)=>usesRemainingText.text=n.ToString();}
namespace TouMarmo.Roles{public class NecromancerRole:RoleBehaviour{}}
namespace TouMarmo.Assets{public static class MarmoAssets{public static LoadableAsset<Sprite> Necromancer=new(){Asset=new(){name="control"}},ReleaseCorpse=new(){Asset=new(){name="release"}},CorpseKill=new(){Asset=new(){name="kill"}};}}
namespace TownOfUs.Modules{public static class TimeLordRewindSystem{public static bool IsRewinding;}}
namespace TouMarmo.Modules{
 public static class CooldownSupport{public static float Scale=1;public static float DisplayScale(PlayerControl p,object button)=>Scale;}
 public static class MarmoSession{public static bool InRound=true;public static bool Alive(PlayerControl p)=>p&&!p.Dead;}
 public static class AbilityLimits{public static int Count(float v)=>v<=0?int.MaxValue:(int)v;}
 public class Setting(float value){public float Value=value;}
 public class Options{public Setting Cooldown=new(30),ControlDuration=new(12),ControlUses=new(3),KillCooldown=new(5),KillsPerControl=new(1);}
 public class State{public bool Active,Paused,Automatic,Killed,KillPermanentlyDisabled,AttackPending;public int Controls,Kills;public float ReadyAt,EndsAt=112,Remaining=8,KillAt;public Vector2 Position;}
 public static class NecromancerRuntime{
  public static Options Options=new();public static State State=new();public static int Requests,Stops,Moves,Attacks;public static DeadBody? Body=new();public static PlayerControl? Victim;
  public static State For(PlayerControl p)=>State;public static DeadBody? Nearest(PlayerControl p,bool automatic)=>Body;public static bool CanUse(PlayerControl p,DeadBody b,bool automatic)=>!State.Active&&Time.time>=State.ReadyAt;
  public static void RpcRequest(PlayerControl p,byte id,bool automatic){Requests++;State.Active=true;State.Controls++;p.moveable=false;}public static void RpcStop(PlayerControl p){Stops++;State.Active=false;State.Paused=false;State.ReadyAt=Time.time+Options.Cooldown.Value;p.moveable=true;}
  public static PlayerControl? Target(PlayerControl p)=>Victim;public static void RpcMove(PlayerControl p,Vector2 position)=>Moves++;public static void RpcAttack(PlayerControl p,PlayerControl victim)=>Attacks++;
 }
}
namespace TownOfUs.Buttons{
 public class TownOfUsRoleButton<T>:UnityEngine.Object{
  public ActionButton? Button=new();public float Timer;public string CooldownTimerFormatString=>"0.0";public virtual string Name=>"";public virtual BaseKeybind Keybind=>Keybinds.SecondaryAction;public virtual Color TextOutlineColor=>new();public virtual float Cooldown=>0;public virtual float InitialCooldown=>0;public virtual LoadableAsset<Sprite> Sprite=>new();
  public virtual bool CanUse()=>PlayerControl.LocalPlayer.moveable;public virtual bool CanClick()=>Timer<=0&&CanUse();public void SetTimer(float time)=>Timer=time;public virtual void FixedUpdateHandler(PlayerControl p){FixedUpdate(p);}protected virtual void FixedUpdate(PlayerControl p){Button?.gameObject.SetActive(p.moveable);}public void OverrideName(string s){if(Button!=null)Button.buttonLabelText.text=s;}public void OverrideSprite(Sprite s){if(Button!=null)Button.sprite=s;}
  public virtual void ClickHandler(){if(!CanClick())return;OnClick();Timer=Cooldown;}protected virtual void OnClick(){}
 }
 public class TownOfUsRoleButton<T,TTarget>:TownOfUsRoleButton<T>where TTarget:class{
  public TTarget? Target;public virtual float Distance=>1;public virtual TTarget? GetTarget()=>null;public void SetOutline(bool active){}
  public override bool CanUse(){Target=GetTarget();return base.CanUse()&&Target!=null;}public override bool CanClick()=>base.CanClick()&&Target!=null;
 }
}
