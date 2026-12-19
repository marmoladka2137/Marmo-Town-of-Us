using TouMarmo.Patches;
using TMPro;
using UnityEngine;
static class Tests {
 static int checks;
 static void Check(bool ok,string reason){checks++;if(!ok)throw new Exception(reason);}
 static void Main(){
  var sample=new TextMeshPro();var graphic=new SpriteRenderer();var camera=new Camera();
  var baseline=2f;var enlarged=baseline*1.10f;
  foreach(var number in new[]{"1","25","125","9999","25.5","123456.78"})foreach(var parentScale in new[]{.5f,1f,2f}){
   var text=new TextMeshPro{text=number};text.transform.parent=new Transform{localScale=new(parentScale,parentScale,1)};
   CooldownVisualStyle.Apply(text,sample,enlarged,Vector3.one);
   CooldownTextBounds.Fit(text,graphic,camera,1.1f);
   var min=text.transform.TransformPoint(text.textBounds.min);var max=text.transform.TransformPoint(text.textBounds.max);
   Check(max.x-min.x<=1.1f*.88f+.001f&&max.y-min.y<=1.1f*.65f+.001f,"Long digits fit icon at any parent scale");
   Check(text.text==number&&text.gameObject.activeInHierarchy,"Styling never changes timer content/visibility");
   if(number=="25")Check(Math.Abs(text.fontSize-enlarged)<.001f,"Normal two-digit cooldown retains exact requested 10% increase");
   var size=text.fontSize;var measurements=text.Measures;
   for(var frame=0;frame<100;frame++){
    CooldownVisualStyle.Apply(text,sample,enlarged,Vector3.one);CooldownTextBounds.Fit(text,graphic,camera,1.1f);
   }
   Check(text.Measures==measurements&&text.fontSize==size,"Stable text has no per-frame mesh regeneration or compounded font growth");
  }
  foreach(var x in new[]{-3.9f,3.9f})foreach(var y in new[]{-2.9f,2.9f}){
   var text=new TextMeshPro{text="25"};text.transform.position=new(x,y,0);graphic.bounds.center=new(x,y,0);
   CooldownVisualStyle.Apply(text,sample,enlarged,Vector3.one);CooldownTextBounds.Fit(text,graphic,camera,1.1f);
   var min=text.transform.TransformPoint(text.textBounds.min);var max=text.transform.TransformPoint(text.textBounds.max);
   Check(min.x>=-3.971f&&max.x<=3.971f&&min.y>=-2.971f&&max.y<=2.971f,"Digits remain on screen at all four corners");
   Check(min.x>=x-.5061f&&max.x<=x+.5061f&&min.y>=y-.4841f&&max.y<=y+.4841f,"Edge correction still stays inside icon");
  }
  var changed=new TextMeshPro{text="25"};graphic.bounds.center=new(0,0,0);
  CooldownVisualStyle.Apply(changed,sample,enlarged,Vector3.one);CooldownTextBounds.Fit(changed,graphic,camera,1.1f);var old=changed.Measures;
  changed.text="99999";CooldownVisualStyle.Apply(changed,sample,enlarged,Vector3.one);CooldownTextBounds.Fit(changed,graphic,camera,1.1f);
  Check(changed.Measures>old&&changed.fontSize<enlarged,"Digit count change triggers one new bounded measurement");
  changed.gameObject.activeInHierarchy=false;old=changed.Measures;CooldownTextBounds.Fit(changed,graphic,camera,1.1f);Check(changed.Measures==old&&!changed.gameObject.activeInHierarchy,"Inactive text never forces layout or visibility");
  Console.WriteLine($"PASS {checks} production cooldown fitting/cache checks using layout API doubles. No actual TMP glyph render or game launched.");
 }
}
