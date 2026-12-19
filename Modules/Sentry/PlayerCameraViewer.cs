using HarmonyLib;
using TownOfUs.Patches.PrefabChanging;
using UnityEngine;
using Object=UnityEngine.Object;

namespace TouMarmo.Modules.Sentry;

// One native Polus surveillance screen, independent of fixed Sentry cameras.
// Its own render texture and navigation stay under the native minigame lifecycle.
public static class PlayerCameraViewer
{
    private static PlanetSurveillanceMinigame? view;
    private static readonly List<PlayerCameraLedger.Camera> feeds=new();
    private static Material? liveMaterial;
    public static bool AllowsMovement=>view&&Minigame.Instance==view&&
        PlayerCameraRuntime.Options.CanMoveWhileViewingCameras&&
        PlayerCameraRuntime.ValidOwner(PlayerControl.LocalPlayer)&&!MeetingHud.Instance;
    public static bool IsPlayerView(Minigame? game)=>view&&game&&game==view;
    public static void Open()
    {
        var owner=PlayerControl.LocalPlayer;
        if(!PlayerCameraRuntime.ValidOwner(owner)||MeetingHud.Instance||Minigame.Instance||!Camera.main)return;
        if(view)Close();
        var polus=PrefabLoader.Polus;
        var console=polus?polus.GetComponentsInChildren<SystemConsole>(true)
            .FirstOrDefault(c=>c.MinigamePrefab && c.MinigamePrefab.TryCast<PlanetSurveillanceMinigame>()):null;
        if(!console||!ShipStatus.Instance)
        {
            Warning("Player Camera: Polus surveillance prefab is not loaded.");
            return;
        }
        feeds.Clear();
        foreach(var feed in PlayerCameraRuntime.For(owner.PlayerId).Cameras)
            if(MarmoSession.Alive(MarmoSession.Player(feed.Target)))feeds.Add(feed);
        if(feeds.Count==0)return;
        var template=TownOfUs.Utilities.SentryCameraUtilities.FindCameraTemplate();
        if(!template){Warning("Player Camera: no surveillance camera template is loaded.");return;}
        var original=ShipStatus.Instance.AllCameras;
        try
        {
            view=Object.Instantiate(console!.MinigamePrefab,Camera.main.transform,false).TryCast<PlanetSurveillanceMinigame>();
            if(!view)throw new InvalidOperationException("Polus surveillance prefab has no camera minigame.");
            view!.transform.localPosition=new Vector3(0,0,-50);
            var nodes=new SurvCamera[feeds.Count];
            for(int i=0;i<feeds.Count;i++)
            {
                var cam=Object.Instantiate(template!,view.transform,false);
                var obj=cam.gameObject;
                obj.name="Sentry player camera "+i;
                foreach(var renderer in obj.GetComponentsInChildren<Renderer>(true))renderer.enabled=false;
                foreach(var animation in obj.GetComponentsInChildren<PowerTools.SpriteAnim>(true))animation.enabled=false;
                foreach(var collider in obj.GetComponentsInChildren<Collider2D>(true))collider.enabled=false;
                cam.Images=Array.Empty<PowerTools.SpriteAnim>();
                cam.CamName="Player Camera "+(i+1);
                cam.NewName=StringNames.None;
                cam.CamSize=2.35f;cam.CamAspect=1f;cam.Offset=Vector3.zero;
                obj.transform.position=MarmoSession.Player(feeds[i].Target)!.transform.position;
                nodes[i]=cam;
                obj.SetActive(true);
            }
            // Native Begin reads this array synchronously. No player camera is
            // registered in the ship's normal security feed list.
            ShipStatus.Instance.AllCameras=nodes;
            owner.NetTransform.Halt();
            view.Begin(null);
            liveMaterial=new Material(view.DefaultMaterial);
            liveMaterial.SetTexture("_MainTex",view.texture);
            Update(view);
        }
        catch(Exception error)
        {
            Error("Player Camera failed to open: "+error);
            Close();
        }
        finally
        {
            if(ShipStatus.Instance)ShipStatus.Instance.AllCameras=original;
        }
    }

    public static void Update(PlanetSurveillanceMinigame game)
    {
        if(!IsPlayerView(game))return;
        if(!PlayerCameraRuntime.ValidOwner(PlayerControl.LocalPlayer)||MeetingHud.Instance||feeds.Count==0)
        {Close();return;}
        var index=Math.Clamp(game.currentCamera,0,feeds.Count-1);
        var feed=feeds[index];
        var target=MarmoSession.Player(feed.Target);
        if(!MarmoSession.Alive(target)){Close();return;}
        var position=target!.transform.position;
        // The native camera is a render-only camera, never the player's main camera.
        game.Camera.transform.position=new Vector3(position.x,position.y,8);
        var options=PlayerCameraRuntime.Options;
        var lost=PlayerCameraLedger.Lost(feed.InstalledAt,Time.time,options.PlayerCameraSignalDuration,options.PlayerCameraSignalLossDuration);
        var comms=PlayerTask.PlayerHasTaskOfType<IHudOverrideTask>(PlayerControl.LocalPlayer);
        game.Camera.enabled=!lost&&!comms;
        game.ViewPort.sharedMaterial=lost||comms?game.StaticMaterial:liveMaterial!;
        // Only native Communications sabotage displays the native text.
        game.SabText.gameObject.SetActive(comms);
        game.LocationName.text="Player Camera "+(index+1);
    }
    public static void Close()
    {
        var game=view;
        if(game&&game!.ViewPort)game.ViewPort.sharedMaterial=game.StaticMaterial;
        view=null;
        feeds.Clear();
        if(liveMaterial)Object.Destroy(liveMaterial);
        liveMaterial=null;
        if(game)game!.Close();
    }
    public static void Closed(Minigame game)
    {
        if(!IsPlayerView(game))return;
        if(view&&view!.ViewPort)view.ViewPort.sharedMaterial=view.StaticMaterial;
        view=null;feeds.Clear();
        if(liveMaterial)Object.Destroy(liveMaterial);
        liveMaterial=null;
    }
}
[HarmonyPatch(typeof(PlanetSurveillanceMinigame),nameof(PlanetSurveillanceMinigame.Update))]
public static class PlayerCameraFollowPatch
{
    [HarmonyPostfix,HarmonyPriority(Priority.Last)]
    public static void Postfix(PlanetSurveillanceMinigame __instance)=>PlayerCameraViewer.Update(__instance);
}
[HarmonyPatch(typeof(PlanetSurveillanceMinigame),nameof(PlanetSurveillanceMinigame.Close))]
public static class PlayerCameraClosePatch
{
    [HarmonyPrefix] public static void Prefix(PlanetSurveillanceMinigame __instance)=>PlayerCameraViewer.Closed(__instance);
}
[HarmonyPatch(typeof(PlanetSurveillanceMinigame),nameof(PlanetSurveillanceMinigame.OnDestroy))]
public static class PlayerCameraDestroyPatch
{
    [HarmonyPrefix] public static void Prefix(PlanetSurveillanceMinigame __instance)=>PlayerCameraViewer.Closed(__instance);
}
