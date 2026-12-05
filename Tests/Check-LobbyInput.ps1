param([string]$Root=(Join-Path $PSScriptRoot '..'))
$ErrorActionPreference='Stop'
function Method([string]$file,[string]$signature){
 $raw=Get-Content (Join-Path $Root $file) -Raw
 $start=$raw.IndexOf($signature); if($start -lt 0){throw "Missing method: $signature"}
 $open=$raw.IndexOf('{',$start);$depth=1;$end=$open+1
 while($depth -gt 0){if($raw[$end] -eq '{'){$depth++};if($raw[$end] -eq '}'){$depth--};$end++}
 $raw.Substring($start,$end-$start)
}
$focus=Method 'Patches/RoleSettingFilterPatches.cs' 'public static void ReleaseSearchFocus()'
$flush=Method 'Patches/RoleSettingFilterPatches.cs' 'private static void FlushPendingSearch()'
$chat=Method 'IntegratedTownOfUs/Patches/Roles/ChatControllerPatches.cs' 'public static void TextBoxPostfix(TextBoxTMP __instance)'
$code=@'
using System;
using System.IO;
using System.Text;
public class Obj {public bool Alive=true;public static implicit operator bool(Obj o)=>o!=null&&o.Alive;}
public class FakeInput:Obj {public bool isFocused; public object gameObject=new object();public int Blurs;public void DeactivateInputField(){isFocused=false;Blurs++;}}
public class EventSystem:Obj {public static EventSystem current; public object currentSelectedGameObject;public void SetSelectedGameObject(object value){currentSelectedGameObject=value;}}
public class FreeChatInputField:Obj {}
public class TextBoxTMP:Obj {public bool Chat,allowAllCharacters,AllowEmail,AllowSymbols;public T GetComponentInParent<T>() where T:class=>Chat?new FreeChatInputField() as T:null;}
public static class Time {public static float unscaledTime;}
public static class ProfilePaths {public static bool IsQa;public static string Root;}
public static class InputProduction {
 public static FakeInput _searchInput;public static bool _searchPending;public static float _searchApplyAt;public static int Applies;
 private static void ApplySearchChange(){_searchPending=false;Applies++;}
 public static void Poll(){FlushPendingSearch();}
'@
$code+=$focus+$flush+$chat+'} '
$code+=@'
public static class LobbyInputChecks {
 static int checks;static void Check(bool value,string name){checks++;if(!value)throw new Exception(name);}
 public static int Run(){
  InputProduction._searchInput=new FakeInput{isFocused=true};
  EventSystem.current=new EventSystem{currentSelectedGameObject=InputProduction._searchInput.gameObject};
  InputProduction.ReleaseSearchFocus();
  Check(!InputProduction._searchInput.isFocused,"Native text focus blurs the toolbar");
  Check(EventSystem.current.currentSelectedGameObject==null,"Toolbar releases selected object");
  InputProduction.ReleaseSearchFocus();Check(InputProduction._searchInput.Blurs==1,"Repeated cleanup is idempotent");
  var unrelated=new object();EventSystem.current.currentSelectedGameObject=unrelated;
  InputProduction.ReleaseSearchFocus();Check(EventSystem.current.currentSelectedGameObject==unrelated,"Unrelated native selection survives");
  InputProduction._searchInput.Alive=false;InputProduction.ReleaseSearchFocus();
  Check(EventSystem.current.currentSelectedGameObject==unrelated,"Destroyed search field cannot change native selection");
  InputProduction._searchInput=null;EventSystem.current=null;InputProduction.ReleaseSearchFocus();Check(true,"Missing menu is safe");
  InputProduction._searchPending=true;InputProduction._searchApplyAt=1;Time.unscaledTime=.9f;InputProduction.Poll();
  Check(InputProduction.Applies==0,"Layout does not run while typing");
  InputProduction._searchApplyAt=1.1f;Time.unscaledTime=1;InputProduction.Poll();Check(InputProduction.Applies==0,"New key postpones layout");
  Time.unscaledTime=1.1f;InputProduction.Poll();Check(InputProduction.Applies==1&&!InputProduction._searchPending,"Burst coalesces into one layout");
  InputProduction.Poll();Check(InputProduction.Applies==1,"Idle frame cannot rebuild list");
  var room=new TextBoxTMP();InputProduction.TextBoxPostfix(room);
  Check(!room.allowAllCharacters&&!room.AllowEmail&&!room.AllowSymbols,"Room-code validation stays native");
  var chat=new TextBoxTMP{Chat=true};InputProduction.TextBoxPostfix(chat);
  Check(chat.allowAllCharacters&&chat.AllowEmail&&chat.AllowSymbols,"Chat retains extended character support");
  InputProduction.TextBoxPostfix(null);Check(true,"Destroyed or missing native field is safe");
  return checks;
 }
}
'@
$code='namespace LobbyInputRegression {'+$code+'}'
Add-Type -TypeDefinition $code -WarningAction SilentlyContinue
"PASS: $([LobbyInputRegression.LobbyInputChecks]::Run()) production input/focus/debounce assertions"
