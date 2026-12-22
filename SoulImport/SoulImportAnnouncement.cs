using TownOfUs.Patches.Options;
using TownOfUs.Utilities;
using UnityEngine;
namespace TownOfUs.Assets;
internal static class SoulImportAnnouncement
{
    internal static void Show(NetworkedPlayerInfo player,string title,string message)
    {
        MiscUtils.AddSystemChat(player,title,message,false,true);
        Draw(TeamChatPatches.PublicChatBubbles.LastOrDefault());
        Draw(TeamChatPatches.MergedChatBubbles.LastOrDefault()?.Bubble);
    }
    private static void Draw(ChatBubble? bubble)
    {
        if (!bubble || !bubble!.Player || !bubble.Player.cosmetics) return;
        bubble.ColorBlindName.gameObject.SetActive(false);
        var cosmetics=bubble.Player.cosmetics;
        cosmetics.skin.gameObject.SetActive(false);
        cosmetics.hat.gameObject.SetActive(false);
        cosmetics.currentBodySprite.BodySprite.enabled=false;
        var portrait=UnityEngine.Object.Instantiate(cosmetics.visor.gameObject,cosmetics.transform);
        UnityEngine.Object.Destroy(portrait.GetComponent<VisorLayer>());
        portrait.GetComponent<SpriteRenderer>().sprite=SoulImportAssets.Portrait.LoadAsset();
        cosmetics.visor.gameObject.SetActive(false);
        cosmetics.transform.localPosition+=new Vector3(0,-.4f,0);
    }
}
