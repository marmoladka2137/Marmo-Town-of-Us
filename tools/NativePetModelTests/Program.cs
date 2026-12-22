using TouMarmo.Modules.Cosmetics;using UnityEngine;using PowerTools;
static class NativeTests{
 static int n;static void Check(bool value,string name){n++;if(!value)throw new Exception(name);}
 static void Main(){
  var clock=new MiniMarmoladaReactionClock();
  Check(clock.Observe(false,0)==MiniMarmoladaReaction.None,"Living pet starts normally");
  clock.Petting(true,1);Check(clock.Observe(false,1.2f)==MiniMarmoladaReaction.Petting,"Native petting event starts response");
  clock.Petting(true,1.5f);Check(Math.Abs(clock.Elapsed(1.5f)-.5f)<.001f,"Held native petting flag cannot restart animation every frame");
  clock.Petting(false,2);Check(clock.Observe(false,2)==MiniMarmoladaReaction.PettingEnd,"Petting ends with a settle transition");clock.Petting(false,2.1f);Check(clock.Observe(false,3.19f)==MiniMarmoladaReaction.None,"Repeated native false flag does not restart settle transition");
  clock.Scared(3);Check(clock.Observe(false,3.2f)==MiniMarmoladaReaction.Death,"Native scared event plays death reaction");
  Check(clock.Observe(true,3.5f)==MiniMarmoladaReaction.Death,"Owner death does not restart an ongoing reaction");
  Check(clock.Observe(true,4.2f)==MiniMarmoladaReaction.Sad,"Reaction transitions into mourning");
  clock.Petting(true,5);Check(clock.Observe(true,5)==MiniMarmoladaReaction.Sad,"Petting cannot override mourning");
  Check(clock.Observe(false,6)==MiniMarmoladaReaction.Petting,"Owner resurrection restores native interaction");
  clock.Petting(false,7);Check(clock.Observe(false,8.19f)==MiniMarmoladaReaction.None,"After revival petting can finish normally");
  var clips=new MiniMarmoladaReactionClips();
  Check(MiniMarmoladaAnatomy.FaceOwner(-1,0,false)&&!MiniMarmoladaAnatomy.FaceOwner(1,0,true),"Pet looks towards owner, independently of owner facing");
  Check(MiniMarmoladaAnatomy.FaceOwner(0,0,true),"Overlapping positions preserve facing without jitter");
  var headObject=new GameObject("calibrated head");var head=headObject.AddComponent<SpriteRenderer>();head.sprite=Sprite.Create(new Texture2D(8,8,TextureFormat.RGBA32,false),new Rect(0,0,8,8),new Vector2(0,0),1);
  var forehead=MiniMarmoladaAnatomy.Forehead(head);var eye=MiniMarmoladaAnatomy.Eye(head);
  Check(forehead.y<head.sprite.bounds.max.y&&forehead.y>eye.y,"Contact is below ears and above eye");
  head.flipX=true;Check(Math.Abs(MiniMarmoladaAnatomy.Forehead(head).x+forehead.x)<.001f,"Head contact mirrors with native hat direction");
  var upperA=new Vector3(0,.5f,0);var upperB=new Vector3(0,1,0);
  var seatedA=MiniMarmoladaAnatomy.Sit(upperA,0,.3f,0,1,1);var seatedB=MiniMarmoladaAnatomy.Sit(upperB,0,.3f,0,1,1);
  Check(Math.Abs(seatedB.y-seatedA.y-.5f)<.001f,"Sitting retains upper body and head proportions");
  var foot=MiniMarmoladaAnatomy.Sit(new(.1f,0,0),0,.3f,0,1,1);
  Check(foot.y>=0&&foot.y<.03f&&foot.x>.1f&&seatedA.y<upperA.y,"Lower body folds to the ground and feet splay rather than squashing the whole model");
  Check(MiniMarmoladaAnatomy.SittingWeight(MiniMarmoladaReaction.Death,0)==0&&MiniMarmoladaAnatomy.SittingWeight(MiniMarmoladaReaction.Death,1.15f)==1&&MiniMarmoladaAnatomy.SittingWeight(MiniMarmoladaReaction.Sad,10)==1,"Death ends in a seated pose retained throughout mourning");
  var testPet=new GameObject("pet").AddComponent<SpriteRenderer>();
  var hand=new GameObject("native hand").AddComponent<SpriteRenderer>();hand.sprite=head.sprite;hand.enabled=true;
  using(var glove=new MiniMarmoladaHand()){
   glove.Draw(hand,testPet,new(.1f,.3f,0),0);
   var draw=testPet.transform.Find("Mini Marmolada petting glove")!.GetComponent<SpriteRenderer>()!;
   Check(hand.forceRenderingOff&&draw.enabled&&draw.sortingOrder>testPet.sortingOrder,"A single visible native glove draws over the pet");
   Check(Math.Abs(draw.bounds.min.y+draw.bounds.size.y*.16f-.3f)<.001f,"Palm meets head in world space");
   glove.Draw(hand,testPet,new(.1f,.3f,0),.1f,true);
   Check(hand.forceRenderingOff&&!draw.enabled,"Both copies of hand hidden behind wall");
   glove.Draw(hand,testPet,new(.1f,.3f,0),.2f);
   Check(hand.forceRenderingOff&&draw.enabled&&!draw.forceRenderingOff,"Glove returns when leaving cover");
   glove.Draw(hand,testPet,new(.1f,.3f,0),.3f,true);
   glove.Release();Check(!hand.forceRenderingOff&&!draw.enabled,"Original hand restored when contact ends behind a wall");
  }
  var partial=clips.Sample(MiniMarmoladaReaction.Petting,.25f);
  Check(partial.x>0&&partial.x<1&&partial.y>0,"Pet looks up while sitting down");
  var release=clips.Sample(MiniMarmoladaReaction.PettingEnd,0);
  Check(release.x==partial.x&&release.y==partial.y,"Short stroke releases continuously");
  var rising=clips.Sample(MiniMarmoladaReaction.PettingEnd,.16f);
  Check(rising.x>0&&rising.x<partial.x,"A short stroke never makes the pet sit deeper after release");
  var following=new MiniMarmoladaReactionClock();
  following.Petting(true,10);
  Check(following.Observe(false,10.1f,true)==MiniMarmoladaReaction.Petting,"Active contact survives motion jitter");
  following.Petting(false,11);
  Check(following.Observe(false,11)==MiniMarmoladaReaction.PettingEnd,"Stationary pet rises on release");
  Check(following.Observe(false,11.02f,true)==MiniMarmoladaReaction.None,"First follow step cancels the seated recovery");
  following.Scared(12);
  Check(following.Observe(true,12.1f,true)==MiniMarmoladaReaction.Death,"Owner motion cannot cancel mourning");
  var end=clips.Sample(MiniMarmoladaReaction.PettingEnd,MiniMarmoladaReactionClock.PetEndDuration);
  Check(end.x==0&&end.y==0,"Full return to standing");
  foreach(var left in new[]{true,false})foreach(var x in new[]{-.2f,.2f}){
   var f=MiniMarmoladaAnatomy.Sit(new(x,0,0),0,.3f,0,1,1,left);
   Check((left?x-f.x:f.x-x)>.2f&&f.y>=0,"Both feet extend forward and stay above floor facing either direction");
  }
  var pressed=clips.Sample(MiniMarmoladaReaction.Petting,1.67f);
  Check(clips.ToeLift>4f,"Seated near foot reacts after palm contact");
  var lifted=clips.Sample(MiniMarmoladaReaction.Petting,2.29f);
  Check(pressed.x==1&&lifted.x==1&&lifted.y-pressed.y>3,"Head follows palm pressure while both feet remain planted");
  var crown=MiniMarmoladaReactionClips.Stroke(.79f);
  var returning=MiniMarmoladaReactionClips.Stroke(1.0f);
  Check(crown.x>.97f&&returning.z>.95f&&returning.y==0,"Hand lifts on its return from the crown");
  var startStroke=MiniMarmoladaReactionClips.Stroke(0);
  var endStroke=MiniMarmoladaReactionClips.Stroke(1.26f);
  Check((startStroke-endStroke).sqrMagnitude<.00001f,"Hand cycles without a spatial jump");
  var dying=clips.Sample(MiniMarmoladaReaction.Death,1.15f);
  foreach(var time in new[]{0f,1f,30f}){
   var sad=clips.Sample(MiniMarmoladaReaction.Sad,time);
   Check(sad.x==1&&sad.y<0&&sad.y==dying.y,"Lowered head remains still after sitting");
  }
  var source=NativeFixture.Player();AmongUsClient.Instance=new(){PlayerPrefab=source};var owner=NativeFixture.Player();var pet=new GameObject("pet root");pet.transform.localScale=new(.35f,.35f,.35f);var reference=pet.AddComponent<SpriteRenderer>();reference.enabled=true;reference.color=Color.white;reference.sortingLayerID=9;reference.sortingOrder=17;reference.maskInteraction=2;reference.transform.localPosition=new(0,-.6f,-.2f);
  Check(MiniMarmoladaNativeModel.Available,"Native player visual source available");
  var native=new MiniMarmoladaNativeModel(pet.transform,reference);var root=pet.transform.Find("Mini Marmolada reaction rig/Mini Marmolada native player model")!.gameObject;var body=root.transform.Find("cloned native body")!.GetComponent<SpriteRenderer>()!;var cosmetics=root.GetComponentsInChildren<CosmeticsLayer>(true).Single();var animator=body.GetComponent<SpriteAnim>()!;
  Check(root.GetComponentsInChildren<PlayerControl>(true).Length==0&&root.GetComponentsInChildren<PlayerPhysics>(true).Length==0,"Render-only clone contains no gameplay/network player components");
  Check(!ReferenceEquals(body,source.cosmetics!.normalBodySprite!.BodySprite)&&!ReferenceEquals(body.sharedMaterial,source.cosmetics.normalBodySprite.BodySprite!.sharedMaterial),"Source player renderer and material remain isolated");
  Check(cosmetics.skin.data.ProdId==MiniMarmoladaNativeModel.SkinId&&cosmetics.hat.Hat.ProdId==MiniMarmoladaNativeModel.HatId&&cosmetics.visor.visorData.ProdId==MiniMarmoladaNativeModel.VisorId,"Marmolada uses fixed actual outfit, independent of owner's outfit");
  Check(source.cosmetics.skin.data.ProdId==""&&owner.cosmetics!.skin.data.ProdId=="","Creating pet cannot edit original player's cosmetics");
  Check(cosmetics.currentPet==null&&!cosmetics.nameText!.gameObject.activeSelf&&!cosmetics.colorBlindText!.gameObject.activeSelf,"No recursive pet or player labels");
  Check(cosmetics.GetComponentsInChildren<SpriteAnimNodeSync>(true).All(s=>s.ParentRenderer==body&&s.Parent==body.GetComponent<SpriteAnimNodes>()),"Hat and visor attachment nodes follow cloned native body");
  owner.MyPhysics!.Animations.Animator.Phase=.3f;Check(native.Tick(owner,false,false,true,1),"Ready native assets replace fallback");
  Check(animator.GetCurrentAnimation()==source.MyPhysics!.Animations.group.IdleAnim&&cosmetics.skin.animator.GetCurrentAnimation()==cosmetics.skin.Idle,"Full body and outfit use actual native idle clips");
  Check(source.MyPhysics.Animations.group.IdleAnim.LastTime==0&&cosmetics.skin.Idle.LastTime==0,"Stationary pet samples the actual idle pose");
  owner.MyPhysics.Animations.Animator.Play(owner.MyPhysics.Animations.group.RunAnim);owner.MyPhysics.Animations.Animator.Phase=.625f;
  native.Tick(owner,false,false,true,1);Check(animator.GetCurrentAnimation()==source.MyPhysics.Animations.group.RunAnim&&cosmetics.skin.animator.GetCurrentAnimation()==cosmetics.skin.Run,"Owner's run animates body and clothing, not a separate leg atlas");
  Check(Math.Abs(source.MyPhysics.Animations.group.RunAnim.LastTime-.625f)<.001f&&Math.Abs(cosmetics.skin.Run.LastTime-.625f)<.001f,"Body and outfit sample actual run clips at owner phase");
  owner.cosmetics!.skin.data.ProdId=MiniMarmoladaNativeModel.SkinId;owner.cosmetics.skin.animator.Play(owner.cosmetics.skin.Run);owner.cosmetics.skin.animator.Phase=.8f;native.Tick(owner,false,false,true,1);Check(Math.Abs(cosmetics.skin.Run.LastTime-.8f)<.001f&&Math.Abs(source.MyPhysics.Animations.group.RunAnim.LastTime-.8f)<.001f,"Matching outfit phase drives both costume and attachment body steps");owner.cosmetics.skin.data.ProdId="";
  var calls=cosmetics.RunCalls;native.Tick(owner,false,true,true,.25f);Check(body.flipX&&cosmetics.FlipX&&cosmetics.RunCalls==calls+1,"Turning updates native body and outfit direction");
  Check(root.GetComponentsInChildren<SpriteRenderer>(true).All(r=>Math.Abs(r.color.a-.25f)<.001f),"Native pet propagates opacity to every visible part");
  native.Tick(owner,false,true,false,1);Check(root.GetComponentsInChildren<SpriteRenderer>(true).All(r=>!r.enabled),"Native pet respects game's hidden state");
  owner.MyPhysics.Animations.Animator.Play(owner.MyPhysics.Animations.group.IdleAnim);native.Tick(owner,false,false,true,1);Check(animator.GetCurrentAnimation()==source.MyPhysics.Animations.group.IdleAnim,"Stopping restores native idle");
  Check(root.GetComponentsInChildren<SpriteRenderer>(true).All(r=>r.sortingLayerID==9&&r.sortingOrder==17&&r.maskInteraction==2),"Native renderer inherits pet sorting and mask");
  native.Tick(owner,false,false,true,1,MiniMarmoladaReaction.Sad,2);
  foreach(var hiddenPose in new[]{MiniMarmoladaReaction.Petting,MiniMarmoladaReaction.PettingEnd,MiniMarmoladaReaction.Death,MiniMarmoladaReaction.Sad})
  {
   native.Tick(owner,false,false,false,1,hiddenPose,.25f);
   Check(root.GetComponentsInChildren<SpriteRenderer>(true).All(s=>!s.enabled) &&
         root.GetComponentsInChildren<MeshRenderer>(true).All(s=>!s.enabled) &&
         root.GetComponentsInChildren<LineRenderer>(true).All(s=>!s.enabled),"No visible parts behind wall: "+hiddenPose);
  }
  native.Tick(owner,false,false,true,1,MiniMarmoladaReaction.Sad,2);
  var boots=root.GetComponentsInChildren<SpriteRenderer>(true).Where(s=>s.gameObject.name.StartsWith("Mini Marmolada seated boot")).ToArray();
  Check(boots.Length==2&&boots.All(s=>s.enabled&&s.sprite!=null&&s.color.a>0&&s.sortingOrder>cosmetics.skin.layer.sortingOrder),"Two visible boots render in front of the skirt");
  Check(boots.All(s=>s.sprite!.texture.width==96&&s.sprite.texture.height==68),"Seated legs use the dedicated shin and sole sprite");
  Check(boots[0].transform.localPosition.x!=boots[1].transform.localPosition.x,"Seated boots have distinct silhouettes");
  var meshes=root.GetComponentsInChildren<MeshFilter>(true);var folded=root.GetComponentsInChildren<MeshRenderer>(true);
  Check(meshes.Length==2&&meshes.All(m=>m.sharedMesh!.vertices.Length>6),"Body/skin meshes really split triangles at hips");
  Check(folded.All(r=>r.enabled&&r.sharedMaterial!=null&&r.Properties!.Textures.ContainsKey("_MainTex")),"Seated mesh uses actual original atlas and material");
  Check(!body.enabled&&!cosmetics.skin.layer.enabled&&cosmetics.hat.FrontLayer.enabled,"Only folded lower layers replace their standing sprites");
  Check(meshes.All(m=>m.sharedMesh!.vertices.Length==m.sharedMesh.uv.Length&&m.sharedMesh.colors.Any(c=>c.a==1)&&m.sharedMesh.colors.Any(c=>c.a<.01f)),"Every split vertex retains texture coordinates and opacity");
  Check(native.TryHeadContact(out var point)&&float.IsFinite(point.x)&&float.IsFinite(point.y),"Native hand reads the current anatomical head anchor");
  Check(root.GetComponentsInChildren<LineRenderer>(true).All(l=>l.enabled),"Seated mourning renders tears");
  var tear=root.GetComponentsInChildren<LineRenderer>(true).Single();
  var cheekPoint=tear.Points[2];
  native.Tick(owner,false,false,true,1,MiniMarmoladaReaction.Sad,9);
  Check((tear.Points[2]-cheekPoint).sqrMagnitude<.000001f && tear.enabled,"Tear stays on the cheek throughout mourning without a falling loop");
  var writes=meshes.Sum(m=>m.sharedMesh!.Writes);native.Tick(owner,false,false,true,.4f,MiniMarmoladaReaction.Sad,2.1f);
  Check(meshes.Sum(m=>m.sharedMesh!.Writes)==writes,"Stable seated pose reuses mesh topology/vertices instead of rebuilding each frame");
  Check(meshes.All(m=>m.sharedMesh!.colors.All(c=>c.a>=0&&c.a<=.401f)&&m.sharedMesh.colors.Any(c=>Math.Abs(c.a-.4f)<.001f)),"Seated meshes follow native opacity");
  native.Tick(owner,false,false,false,1,MiniMarmoladaReaction.Sad,2.2f);Check(folded.All(r=>!r.enabled),"Seated pet obeys native hidden state");
  native.Tick(owner,false,false,true,1);Check(folded.All(r=>!r.enabled)&&body.enabled&&cosmetics.skin.layer.enabled,"Revival returns exact native walking/idle renderers");
  var owned=body.sharedMaterial!;native.Dispose();native.Dispose();Check(root.Destroyed&&owned.Destroyed,"Native clone and owned material disposed idempotently");Check(!source.gameObject.Destroyed&&!source.cosmetics.normalBodySprite.BodySprite.sharedMaterial!.Destroyed,"Disposal preserves source player and shared assets");Check(!native.Tick(owner,true,false,true,1),"Disposed model cannot update");
  NativeFixture.AssetsReady=false;var pending=new MiniMarmoladaNativeModel(pet.transform,reference);Check(!pending.Tick(owner,true,false,true,1),"Asynchronous cosmetics keep fallback until all assets are ready");NativeFixture.AssetsReady=true;Check(pending.Tick(owner,true,false,true,1),"Pending model recovers after cosmetic load");pending.Dispose();
  Check(cosmetics.skin.layer.gameObject.activeInHierarchy&&body.gameObject.activeInHierarchy,"Selected native body and outfit paths explicitly active");
  Check(animator.enabled&&!animator.Paused&&animator.Speed==1&&!animator.m_animator!.enabled&&animator.m_animator.speed==1&&animator.m_animator.cullingMode==AnimatorCullingMode.AlwaysAnimate,"Body controller disabled after direct curve sampling, preserving native assets");
  Check(cosmetics.skin.animator.enabled&&!cosmetics.skin.animator.Paused&&!cosmetics.skin.animator.m_animator!.enabled,"Outfit controller cannot overwrite sampled sprite pose");
  Check(source.MyPhysics.Animations.group.RunAnim.Samples>0&&cosmetics.skin.Run.Samples>0,"Native clip curves are sampled without relying on Animator.Update(0)");
  Check(cosmetics.ColorId==7&&cosmetics.bodySprites.Count==1&&cosmetics.bodySprites[0].BodySprite==body,"Model owns a white body definition without sharing prefab body lists");
  var nestedSource=NativeFixture.Player();var animationRoot=new GameObject("animation root");animationRoot.transform.SetParent(nestedSource.transform,false);nestedSource.cosmetics!.normalBodySprite!.BodySprite!.transform.SetParent(animationRoot.transform,false);var separate=animationRoot.AddComponent<SpriteAnim>();animationRoot.AddComponent<SpriteAnimNodes>();nestedSource.MyPhysics!.Animations.group.SpriteAnimator=separate;separate.Play(nestedSource.MyPhysics.Animations.group.IdleAnim);AmongUsClient.Instance.PlayerPrefab=nestedSource;
  var secondPet=new GameObject("second pet");var ref2=secondPet.AddComponent<SpriteRenderer>();ref2.color=Color.white;var nested=new MiniMarmoladaNativeModel(secondPet.transform,ref2);Check(nested.Tick(owner,true,false,true,1),"Renderer below animator root retains native binding paths");Check(secondPet.GetComponentsInChildren<SpriteAnim>(true).Any(a=>a.Clip==nestedSource.MyPhysics.Animations.group.RunAnim),"Nested visual hierarchy uses the native run clip");nested.Dispose();AmongUsClient.Instance.PlayerPrefab=source;
  var oldPhysics=source.MyPhysics;source.MyPhysics=null!;Check(MiniMarmoladaNativeModel.CanCreate(owner),"Live owner source does not depend on initialized PlayerPrefab.MyPhysics cache");var fromLive=new MiniMarmoladaNativeModel(pet.transform,reference,owner);Check(fromLive.Tick(owner,true,false,true,1),"Pet model constructs from the actual player's initialized animations");fromLive.Dispose();source.MyPhysics=oldPhysics;
  var frames=new[]{Sprite.Create(new Texture2D(8,8,TextureFormat.RGBA32,false),new Rect(0,0,8,8),new Vector2(0,0),1),Sprite.Create(new Texture2D(8,8,TextureFormat.RGBA32,false),new Rect(0,0,8,8),new Vector2(0,0),1)};
  var movingPet=new GameObject("sampled walking pet");var ref3=movingPet.AddComponent<SpriteRenderer>();ref3.color=Color.white;var sampled=new MiniMarmoladaNativeModel(movingPet.transform,ref3);var sampledCosmetics=movingPet.GetComponentsInChildren<CosmeticsLayer>(true).Single();sampledCosmetics.skin.Run.Frames=frames;
  owner.MyPhysics.Animations.Animator.Play(owner.MyPhysics.Animations.group.RunAnim);owner.MyPhysics.Animations.Animator.Phase=0;Time.time=1;sampled.Tick(owner,true,false,true,1);Check(sampledCosmetics.skin.layer.sprite==frames[0],"First genuine costume run frame sampled");Time.time=1.25f;sampled.Tick(owner,true,false,true,1);Time.time=1.5f;sampled.Tick(owner,true,false,true,1);Check(sampledCosmetics.skin.layer.sprite==frames[1],"Pet sprite actually changes frame even when owner's body phase is frozen");
  Check(sampledCosmetics.GetComponentsInChildren<SpriteAnimNodeSync>(true).All(x=>x.Syncs>=3),"Head and visor nodes updated after each sampled step");sampledCosmetics.skin.skin.RunLeftAnim=new(){name="native left run"};Time.time=1.6f;sampled.Tick(owner,true,true,true,1);Check(sampledCosmetics.skin.skin.RunLeftAnim.Samples>0,"Turning samples the native left-facing costume run when available");sampled.Dispose();
  var normalDefinition=source.cosmetics.normalBodySprite;source.cosmetics.bodySprites.Add(normalDefinition);source.cosmetics.normalBodySprite=null;source.cosmetics.currentBodySprite=null;
  var classicBody=new GameObject("separate legacy classic body");classicBody.transform.SetParent(source.transform,false);var classicAnimator=classicBody.AddComponent<SpriteAnim>();classicBody.AddComponent<SpriteRenderer>();source.MyPhysics.Animations.animationGroups.Insert(0,new(){BodyType=PlayerBodyTypes.Classic,SpriteAnimator=classicAnimator});
  var normalPet=new GameObject("normal vs classic regression");var normalRef=normalPet.AddComponent<SpriteRenderer>();normalRef.color=Color.white;var normalModel=new MiniMarmoladaNativeModel(normalPet.transform,normalRef);Check(normalModel.Tick(owner,true,false,true,1),"Serialized Normal definition resolves with uninitialized prefab body caches and separate Classic group");Check(normalPet.GetComponentsInChildren<CosmeticsLayer>(true).Single().currentBodySprite!.Type==PlayerBodyTypes.Normal,"Pet uses Normal body and Walk group, never legacy Classic");normalModel.Dispose();source.cosmetics.normalBodySprite=source.cosmetics.currentBodySprite=normalDefinition;
  source.cosmetics.normalBodySprite.BodySprite.gameObject.AddComponent<PlayerControl>();try{new MiniMarmoladaNativeModel(pet.transform,reference);throw new Exception("Unsafe source accepted");}catch(InvalidOperationException){Check(true,"Unsafe source with gameplay components is rejected before cloning");}
  var shadowPet=new GameObject("shadow pet");shadowPet.transform.localScale=new(.35f,.35f,.35f);var shadowBehaviour=shadowPet.AddComponent<PetBehaviour>();
  var artGo=new GameObject("art");artGo.transform.SetParent(shadowPet.transform,false);artGo.transform.position=new(.22f,.1f,0);var art=artGo.AddComponent<SpriteRenderer>();
  var shadowGo=new GameObject("shadow");shadowGo.transform.SetParent(shadowPet.transform,false);var shadow=shadowGo.AddComponent<SpriteRenderer>();shadow.sprite=Sprite.Create(new Texture2D(8,8,TextureFormat.RGBA32,false),new Rect(0,0,8,8),new Vector2(0,0),1);shadowBehaviour.shadows=new[]{shadow};
  MiniMarmoladaShadow.Align(shadowBehaviour,art);Check(Math.Abs(shadow.transform.localScale.x*.35f-MiniMarmoladaShadow.Width)<.001f&&Math.Abs(shadow.transform.localScale.y*.35f-MiniMarmoladaShadow.Height)<.001f,"Native shadow resized in world space independent of .35 template scale");
  Check(Math.Abs(shadow.transform.localPosition.x-.22f)<.001f&&Math.Abs(shadow.transform.localPosition.y-.1f)<.001f,"Native shadow follows artwork offset at the feet");
  var shadowScale=shadow.transform.localScale;MiniMarmoladaShadow.Align(shadowBehaviour,art);Check(Math.Abs(shadow.transform.localScale.x-shadowScale.x)<.001f,"Repeated shadow alignment never compounds scaling");
  art.transform.position=new(-.22f,.1f,0);MiniMarmoladaShadow.Align(shadowBehaviour,art);Check(Math.Abs(shadow.transform.localPosition.x+.22f)<.001f,"Shadow follows facing/trailing offset changes");
  var gait=new MiniMarmoladaGait();Check(Math.Abs(gait.Sample(1,true,1,true,.2f)-.2f)<.001f,"Gait aligns with actual first step");Check(Math.Abs(gait.Sample(1.1f,true,1,true,.2f)-.3f)<.001f,"Frozen source phase does not freeze the pet");Check(Math.Abs(gait.Sample(1.2f,true,1,true,.6f)-.6f)<.001f,"Advancing source realigns the step cycle");Check(gait.Sample(1.3f,false,1,false,0)==0,"Stopping resets idle pose");Check(float.IsFinite(gait.Sample(1.4f,true,0,true,float.NaN)),"Invalid source phase/clip duration cannot poison gait");
  Console.WriteLine($"PASS {n} checks against production native player model with Unity/animation/cosmetic API doubles. No game launched.");
 }
}
