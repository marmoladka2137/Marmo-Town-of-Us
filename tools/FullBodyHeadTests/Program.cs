using System.Reflection;
using TouMarmo.Modules.Cosmetics;

int checks=0;
void Check(bool valid,string label){ checks++; if(!valid) throw new Exception(label); }
bool Close(float x,float y)=>Math.Abs(x-y)<.0001f;
var layout=typeof(FullBodyHeadVisual);
void Invoke(string method,params object[] args)=>layout.GetMethod(method,BindingFlags.NonPublic|BindingFlags.Static)!.Invoke(null,args);

Check(Close(HeadHatLayout.PixelsPerUnit(100,200),200/2.45f),"Original masks and previews unchanged");
Check(HeadHatLayout.LongestSideFor(11)>HeadHatLayout.LongestSide,"Winged egg enlarged");
Check(HeadHatLayout.LongestSideFor(13)>HeadHatLayout.LongestSide && HeadHatLayout.PivotY(1081,1455,13)>.5f,"Ollo enlarged and lowered");
Check(Close((HeadHatLayout.PivotY(1081,1455,13)-.5f)*1455/HeadHatLayout.PixelsPerUnit(1081,1455,13),.22f),"Ollo lowered by .22 world units");
Check(Close(HeadHatLayout.PivotY(1081,1455,0),.5f),"Inventory preview remains centered");

var body=new SpriteRenderer {sprite=new Sprite("Crewmate",1.5f)};
var image=new SpriteRenderer {sprite=new Sprite("Kopie sobie",2.85f),flipX=true};
image.transform.localPosition=new(.2f,.7f,0);
var originalPosition=image.transform.localPosition;
var originalScale=image.transform.localScale;
var extra=new SpriteRenderer {forceRenderingOff=true};
var cosmetic=new CosmeticsLayer();
var hat=cosmetic.hat;
hat.Cosmetics=cosmetic;hat.Hat=new HatData(HeadHatLayout.FullBodyProductId);
hat.FrontLayer=image;hat.Parent=body;
cosmetic.currentBodySprite=new PlayerBodySprite{BodySprite=body,LongModeParts=[extra]};
void Update()
{
    Invoke("BeforeLateUpdate",hat);
    Invoke("AfterLateUpdate",hat);
}
Update();
Check(!body.forceRenderingOff && !cosmetic.skin.layer.forceRenderingOff && !cosmetic.visor.Image.forceRenderingOff,"Cutout retains native body, skin and visor");
Check(!image.forceRenderingOff&&image.enabled&&image.flipX,"Full art keeps native visibility and facing");
Check(Close(image.bounds.size.y,body.bounds.size.y*1.05f),"Fit to entire body");
Check(Close(image.bounds.min.y,body.bounds.min.y+.10f),"Feet align to native character");
body.flipX=true; Update();
Check(!image.flipX,"Left-facing native player gets reversed cutout");
body.flipX=false; Update();
Check(image.flipX,"Right-facing native player gets reversed cutout");
var adjustedPosition=image.transform.localPosition;var adjustedScale=image.transform.localScale;
for(int i=0;i<100;i++) Update();
Check(image.transform.localPosition==adjustedPosition&&image.transform.localScale==adjustedScale,"No scale/position accumulation across frames");

Invoke("BeforeSetHat",hat,new HatData("mtou.hat.head13"));
hat.Hat=new HatData("mtou.hat.head13");
Check(!body.forceRenderingOff&&!cosmetic.skin.layer.forceRenderingOff&&!cosmetic.visor.Image.forceRenderingOff,"Changing hat restores vanilla renderers");
Check(extra.forceRenderingOff,"Preserves pre-existing hidden state");
Check(image.transform.localPosition==originalPosition&&image.transform.localScale==originalScale,"Original transform restored");
hat.Hat=new HatData(HeadHatLayout.FullBodyProductId);Update();
Invoke("HatVisibilityChanged",cosmetic,false);
Check(!body.forceRenderingOff,"Hiding cosmetics releases replacement");
Update();
image.enabled=false;Update();
Check(!body.forceRenderingOff,"Invisible hat does not leave body invisible");
image.enabled=true;Update();
var newBody=new SpriteRenderer {sprite=new Sprite("OtherBody",2f)};
cosmetic.currentBodySprite=new PlayerBodySprite{BodySprite=newBody};
hat.Parent=newBody;Update();
Check(!body.forceRenderingOff&&!newBody.forceRenderingOff,"Body type switch keeps both native renderers unchanged");
Check(Close(image.bounds.min.y,newBody.bounds.min.y+.10f),"New body feet aligned");
Invoke("OnDestroy",hat);
Check(!newBody.forceRenderingOff&&!cosmetic.skin.layer.forceRenderingOff,"Destroying visual restores renderer state");
Check(image.transform.localPosition==originalPosition&&image.transform.localScale==originalScale,"Destroying restores original pose");
Console.WriteLine($"PASS {checks} production head layout and full-body cosmetic lifecycle checks with API doubles.");
