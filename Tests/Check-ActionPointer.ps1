$ErrorActionPreference='Stop'
$source=Get-Content "$PSScriptRoot/../Modules/ActionPointer.cs" -Raw
$source=$source.Replace('namespace TouMarmo.Modules;','namespace TouMarmo.Modules {')+'}'
$source+=@"
namespace TownOfUs {public static class TownOfUsPlugin { public static bool IsAndroid; }}
namespace UnityEngine {
 public struct Vector3 { public int x; }
 public enum TouchPhase {Began,Moved,Stationary,Ended,Canceled}
 public struct Touch {public Vector3 position; public TouchPhase phase;}
 public static class Input {
   public static Touch[] touches=Array.Empty<Touch>();
   public static int touchCount=>touches.Length;
   public static Touch GetTouch(int i)=>touches[i];
   public static Vector3 mousePosition=new(){x=10};
   public static bool mouse;
   public static bool GetMouseButtonDown(int index)=>mouse;
 }
}
public class PointerTests{
 static void Expect(bool pressed,int x){
  if(TouMarmo.Modules.ActionPointer.Pressed(out var p)!=pressed || p.x!=x)throw new System.Exception("Unexpected pointer");
 }
 public static void Run(){
  Expect(false,10);Input.mouse=true;Expect(true,10);
  TownOfUs.TownOfUsPlugin.IsAndroid=true;
  Input.touches=new[]{new Touch{phase=TouchPhase.Stationary},new Touch{phase=TouchPhase.Began,position=new(){x=21}}};
  Expect(true,21);
  foreach(var phase in new[]{TouchPhase.Moved,TouchPhase.Stationary,TouchPhase.Ended,TouchPhase.Canceled}){
   Input.touches[1].phase=phase; Expect(false,0);
  }
  Input.touches=new[]{
    new Touch{phase=TouchPhase.Began,position=new(){x=21}},
    new Touch{phase=TouchPhase.Began,position=new(){x=31}}
  };
  if(!TouMarmo.Modules.ActionPointer.Pressed(out var p,v=>v.x==31)||p.x!=21)
   throw new System.Exception("HUD touch must not swallow a separate world tap");
  if(TouMarmo.Modules.ActionPointer.Pressed(out _,_=>true))
   throw new System.Exception("All touches on HUD must be ignored");
  Input.touches=System.Array.Empty<Touch>(); Expect(false,0);
 }
}
"@
Add-Type -TypeDefinition ("#nullable enable`nusing System;" + $source)
[PointerTests]::Run()
'PASS: 10 simulated pointer checks including held joystick, filtered HUD touches and mouse'
