using System.Reflection;
using UnityEngine;
using TouMarmo.Modules.TrollLobby;

int checks=0;
void Check(bool valid,string label){ checks++; if(!valid) throw new Exception(label); }
var general=new GameObject();var chat=new GameObject();
var mode=new PassiveButton();mode.transform.parent=general.transform;mode.transform.position=new(2,2,0);mode.SelectButton(true);
var hide=new PassiveButton();hide.transform.parent=general.transform;hide.transform.position=new(4,2,0);
var region=new GameObject();region.transform.parent=general.transform;region.transform.position=new(3,-.6f,0);region.Collider=new(region);
var menu=new CreateGameOptions { modeButtons=[mode,hide],serverButton=region,contentObjects=[general,chat] };
var type=typeof(TrollCreationToggle);
void Invoke(string method,params object[] args)=>type.GetMethod(method,BindingFlags.NonPublic|BindingFlags.Static)!.Invoke(null,args);

general.SetActive(false);
Invoke("Start",menu);
Check(general.transform.Find("TrollLobbyToggle")==null,"Do not instantiate from inactive General page");
general.SetActive(true); chat.SetActive(false);
Invoke("AfterOpenTab",menu);
var toggle=general.transform.Find("TrollLobbyToggle")?.GetComponent<PassiveButton>();
Check(toggle!=null&&toggle.gameObject.activeInHierarchy,"General shows native toggle once activated");
Check(toggle!.buttonText.text=="TROLL: OFF"&&!TrollRuntime.CreationEnabled,"Defaults to OFF");
Check(toggle.Clickable&&menu.ControllerSelectable.Contains(toggle),"Native click collider and controller entry");
Check(Math.Abs(toggle.transform.position.y-region.transform.position.y)<.001f&&toggle.transform.position.x>region.transform.position.x,"Small control sits beside the visible region row");
toggle.OnClick.Invoke();
Check(TrollRuntime.CreationEnabled&&toggle.buttonText.text=="TROLL: ON"&&toggle.IsSelected(),"Toggle click enables upcoming Troll Lobby");
Invoke("AfterShow",menu);
Check(general.transform.ChildCount("TrollLobbyToggle")==1&&menu.ControllerSelectable.Count==1,"Repeated show cannot duplicate UI");
general.SetActive(false);chat.SetActive(true);
Invoke("AfterOpenTab",menu);
Check(!toggle.gameObject.activeInHierarchy&&TrollRuntime.CreationEnabled,"Chat hides button without clearing selection");
general.SetActive(true);chat.SetActive(false);
Invoke("AfterOpenTab",menu);
Check(toggle.gameObject.activeInHierarchy&&toggle.buttonText.text=="TROLL: ON","Returning to General keeps choice");
Invoke("BeginShow");Invoke("AfterShow",menu);
Check(toggle.buttonText.text=="TROLL: OFF"&&!TrollRuntime.CreationEnabled,"New creation starts disabled");
toggle.OnClick.Invoke();toggle.OnClick.Invoke();
Check(!TrollRuntime.CreationEnabled,"Second click disables");
Console.WriteLine($"PASS {checks} production Troll Lobby creation UI checks with simulated native menu.");
