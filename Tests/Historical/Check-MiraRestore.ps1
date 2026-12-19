param([string]$Root=(Join-Path $PSScriptRoot '..'),[string]$Upstream='')
$ErrorActionPreference='Stop'
if(!$Upstream){$Upstream="$Root/../../work/TOU-Mira/TownOfUs/Modules/DraftMode/UI/DraftSelectionMinigame.cs"}
function Extract([string]$text,[string]$signature){
 $a=$text.IndexOf($signature);if($a-lt 0){throw "Missing: $signature"}
 $b=$text.IndexOf('{',$a);$depth=1;$e=$b+1
 while($depth-gt 0){if($text[$e]-eq '{'){$depth++};if($text[$e]-eq '}'){$depth--};$e++}
 $text.Substring($a,$e-$a)
}
$mira=Get-Content "$Root/Modules/DraftPresentation/DraftMiraScreen.cs" -Raw
$original=Get-Content $Upstream -Raw
$wrapper=Get-Content "$Root/IntegratedTownOfUs/Modules/DraftMode/UI/DraftSelectionMinigame.cs" -Raw
$overlay=Get-Content "$Root/IntegratedTownOfUs/Modules/DraftMode/UI/DraftStatusOverlay.cs" -Raw
$shuffle=Get-Content "$Root/IntegratedTownOfUs/Modules/DraftMode/DraftShuffleButton.cs" -Raw
$cancel=Get-Content "$Root/IntegratedTownOfUs/Modules/DraftMode/DraftCancelButton.cs" -Raw
foreach($signature in @('private static PassiveButton CreateCard','private static IEnumerator CoAnimateCardIn','private void UpdateCardIdleMotion')){
 $actual=Extract $mira $signature
 $actual=$actual.Replace('DraftMiraLabels.Replace(actualCard.GetChild(0).GetComponent<TextMeshPro>())','actualCard.GetChild(0).GetComponent<TextMeshPro>()')
 $actual=$actual.Replace('DraftMiraLabels.Replace(actualCard.GetChild(2).GetComponent<TextMeshPro>())','actualCard.GetChild(2).GetComponent<TextMeshPro>()')
 $actual=$actual.Replace('Time.unscaledDeltaTime','Time.deltaTime')
 if(($actual -replace '\s','') -ne ((Extract $original $signature) -replace '\s','')){throw "Mira geometry/animation changed: $signature"}
}
if(!$mira.Contains('_screenRoot = Instantiate(prefab);') -or !$mira.Contains('private const float CardScaleForCount = 0.55f;')){throw 'Full original Mira prefab/layout not restored'}
if($wrapper.Contains('DraftLayout.Fit') -or $wrapper.Contains('DraftMiraAppearance.Control')){throw 'Replacement grid or cloned controls still used'}
if(($mira+$overlay) -match '\.font\s*=|\.fontMaterial\s*=|AddComponent<TextMeshPro>'){throw 'Unsafe fresh font initialization remains'}
if(!$overlay.Contains('DraftUiState.Capture()') -or $overlay.Contains('_cachedGsm.gameObject.SetActive(false)')){throw 'Native GameStartManager lifecycle must remain active'}
'PASS original Mira prefab, card layout, tilt, hover, idle/reveal animations and safe text/HUD lifecycle comparison.'
$code=@'
#nullable enable annotations
using System;using System.Linq;using System.Collections.Generic;
public record struct Color(float r,float g,float b,float a=1){public static Color Lerp(Color x,Color y,float t)=>new(x.r+(y.r-x.r)*t,x.g+(y.g-x.g)*t,x.b+(y.b-x.b)*t,x.a+(y.a-x.a)*t);}
public record struct Vector3(float x,float y,float z){public static Vector3 one=>new(1,1,1);public static Vector3 operator*(Vector3 a,float b)=>new(a.x*b,a.y*b,a.z*b);public static Vector3 operator+(Vector3 a,Vector3 b)=>new(a.x+b.x,a.y+b.y,a.z+b.z);}
public class Transform{public Vector3 localScale,localPosition;}
public class SpriteRenderer{public Color color;public Transform transform=new();}
public static class Time{public static float unscaledDeltaTime=.016f;}
public static class Mathf{public static float Clamp01(float x)=>Math.Clamp(x,0,1);public static float Sin(float x)=>MathF.Sin(x);public static float Cos(float x)=>MathF.Cos(x);public static float MoveTowards(float x,float y,float delta)=>Math.Abs(y-x)<=delta?y:x+Math.Sign(y-x)*delta;}
public class Glow{
 public object _selectionBackdrop=new();public float _backdropTime,_backdropPulse,_duration=5;
 public Color _backdropPulseColor=new(0,.95f,1,.4f);public Func<float> _remaining=()=>5;
 public SpriteRenderer _selectionBackdropWash=new(),_selectionBackdropHorizon=new(),_selectionBackdropFlash=new();
 public List<SpriteRenderer> _selectionBackdropBeams=new(),_selectionBackdropParticles=new();public List<Vector3> _selectionBackdropParticleBase=new();
'@
$code+=(Extract $mira 'private void UpdateSelectionBackdrop').Replace('private void','public void')+'}'
$code+=@'
public class RoleBehaviour{}
public class PlayerControl{public static PlayerControl LocalPlayer=new();public byte PlayerId=0;}
public class Flag{public bool Value=true;}
public class DraftFlowOptions{public Flag RoleShuffle=new();}
public static class OptionGroupSingleton<T> where T:new(){public static T Instance=new();}
public class State{public bool IsPickingNow=true,HasPicked;}
public static class DraftManager{public static bool IsDraftActive=true;public static State State=new();public static State GetStateForPlayer(byte id)=>State;}
public static class DraftScreenController{public static bool CanShuffle=true,IsChoosingModifier;}
public class AmongUsClient{public static AmongUsClient Instance=new();public bool AmHost=true;}
public class Shuffle{public bool Disabled;public int MaxUses=2,UsesLeft=2;
'@
$code+=(Extract $shuffle 'public override bool Enabled').Replace('override ','')
$code+=(Extract $shuffle 'public override bool CanUse').Replace('override ','')+'}'
$code+='public class Cancel{public bool Disabled;'+(Extract $cancel 'public override bool Enabled').Replace('override ','')+'}'
$code+=@'
public static class Checks{
 public static int Run(){int n=0;void Check(bool v,string s){n++;if(!v)throw new Exception(s);}
 var glow=new Glow();float left=5;glow._remaining=()=>left;
 Color previous=new();
 for(int i=0;i<=100;i++){
  left=5*(1-i/100f);glow.UpdateSelectionBackdrop();var c=glow._selectionBackdropWash.color;
  Check(c.a<.25f&&c.a>0,"Original soft glow remains subtle rather than a full-screen green fill");
  if(i==0)Check(c.g>c.r,"Countdown starts with green glow");
  if(i>0)Check(c.r>=previous.r&&c.g<=previous.g,"Only time smoothly takes glow from green toward red");previous=c;
 }
 Check(previous.r>previous.g,"Expired countdown ends with red glow");
 var shuffle=new Shuffle();var cancel=new Cancel();
 Check(shuffle.Enabled(null)&&shuffle.CanUse()&&cancel.Enabled(null),"Registered Mira HUD buttons work while the coordinator exists");
 DraftScreenController.CanShuffle=false;Check(!shuffle.CanUse(),"Unready/accepted/expired stage cannot shuffle");DraftScreenController.CanShuffle=true;
 DraftScreenController.IsChoosingModifier=true;Check(!shuffle.Enabled(null),"Modifier stage never exposes shuffle");DraftScreenController.IsChoosingModifier=false;
 shuffle.UsesLeft=0;Check(!shuffle.CanUse(),"Exhausted original HUD shuffle is blocked");shuffle.UsesLeft=2;
 DraftManager.State.HasPicked=true;Check(!shuffle.Enabled(null),"Confirmed role cannot shuffle");DraftManager.State.HasPicked=false;
 AmongUsClient.Instance.AmHost=false;Check(!cancel.Enabled(null),"Only host sees Cancel");AmongUsClient.Instance.AmHost=true;
 DraftManager.IsDraftActive=false;Check(!shuffle.Enabled(null)&&!cancel.Enabled(null),"Both native buttons stop after draft");
 return n;}
}
'@
Add-Type -TypeDefinition $code
"PASS $([Checks]::Run()) actual Mira glow and registered native-button eligibility checks (Unity API doubles)."
