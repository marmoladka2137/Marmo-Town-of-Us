using HarmonyLib;
using MiraAPI.Modifiers;
using UnityEngine;

namespace TouMarmo.Modules.BallisticShield;

// Keep Mira's native meeting action, but outside its centered role grid.
[HarmonyPatch(typeof(MeetingHud),nameof(MeetingHud.Update))]
public static class BallisticShieldMeetingButton
{
    private static ActionButton? view;
    private static float nextLayout;
    private static readonly float[] Slots = [-1.85f,-1.45f,-1.05f,1.45f,1.85f];
    internal static void Attach(ActionButton button,Transform grid)
    {
        view=button;
        button.transform.SetParent(grid.parent,true);
        button.transform.localPosition=new Vector3(Slots[0],grid.localPosition.y,grid.localPosition.z);
        button.gameObject.SetActive(false);
        nextLayout=0;
    }

    [HarmonyPostfix] public static void Update(MeetingHud __instance)
    {
        if (!view) return;
        var local=PlayerControl.LocalPlayer;
        if(!MarmoSession.Alive(local) || !MarmoSession.GameActive ||
           __instance.state is not (MeetingHud.MeetingStates.Discussion or MeetingHud.MeetingStates.NotVoted or MeetingHud.MeetingStates.Voted) ||
           local.GetModifier<BallisticShieldModifier>() is not {State.Used:false})
        {
            if(view!.gameObject.activeSelf)view.gameObject.SetActive(false);
            return;
        }
        if(Time.unscaledTime<nextLayout)return;
        nextLayout=Time.unscaledTime+.2f;
        var tr=view!.transform;
        var buttons=__instance.GetComponentsInChildren<PassiveButton>();
        foreach(var x in Slots)
        {
            var position=tr.parent.TransformPoint(new Vector3(x,tr.localPosition.y,tr.localPosition.z));
            var bounds=new Bounds(position,Vector3.Scale(tr.parent.lossyScale,new Vector3(.76f,.76f,1)));
            bool occupied=buttons.Any(other=>other&&other.gameObject.activeInHierarchy&&!other.transform.IsChildOf(tr)&&
                other.GetComponents<Collider2D>().Any(c=>c.enabled&&c.bounds.min.x<bounds.max.x&&c.bounds.max.x>bounds.min.x&&c.bounds.min.y<bounds.max.y&&c.bounds.max.y>bounds.min.y));
            if(occupied)continue;
            tr.position=position;
            if(!view.gameObject.activeSelf)view.gameObject.SetActive(true);
            return;
        }
        view.gameObject.SetActive(false);
    }
}
