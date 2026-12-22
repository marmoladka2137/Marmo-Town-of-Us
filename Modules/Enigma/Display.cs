using HarmonyLib;
using UnityEngine;

namespace TouMarmo.Modules.Enigma;

public static partial class EnigmaRuntime
{
    private static string LastChat = "", OfferText = "";
    private static readonly string[] PolishNames = ["","Śledztwo","Podejrzenie","Zaufanie","Eksploracja","Awaria","Odkrycie","Poświęcenie","Świadek","Udział"];
    private static readonly string[] English = ["","Inspect 3 different players","Inspect an Impostor or Neutral","Inspect 2 different Crewmates",
        "Visit 5 different rooms","Be at a panel when its sabotage is fixed","Report a dead body",
        "Vote for a Crewmate who gets ejected","Witness a successful ability nearby","Vote for a player"];
    private static readonly string[] PolishText = ["","Zbadaj 3 różnych graczy","Zbadaj Impostora lub Neutrala","Zbadaj 2 różnych członków załogi",
        "Odwiedź 5 różnych pomieszczeń","Bądź przy panelu podczas naprawy sabotażu","Zgłoś ciało",
        "Zagłosuj na wyrzuconego członka załogi","Zobacz udane użycie zdolności z bliska","Zagłosuj na gracza"];
    internal static string Label(Goal g) => Polish ? PolishNames[(int)g] : g.ToString();
    internal static string Description(Goal g) => (Polish ? PolishText : English)[(int)g];

    private static bool ChatReady() => HudManager.Instance && HudManager.Instance.Chat &&
        HudManager.Instance.Chat.scroller && HudManager.Instance.Chat.scroller.Inner;

    private static void FlushReveals() => Inbox.Deliver(Meeting, MeetingHud.Instance && ChatReady(), ShowReveal);

    private static void ShowReveal(string message)
    {
        TownOfUs.Patches.Options.TeamChatPatches.CheckChatScrollers();
        MiscUtils.AddSimpleSystemChat("<color=#C794FF><b>ENIGMA — INVESTIGATION COMPLETE</b></color>",message,false,true);
    }

    private static void ShowPrivate()
    {
        var s = View!;
        if (!Local || !ChatReady()) return;
        if (LastOptions != s.Meeting || LastChat.Length == 0)
            TownOfUs.Patches.Options.TeamChatPatches.CheckChatScrollers();
        var key=$"{s.Meeting}/{s.Stage}/{s.History.Length}/{s.Clues.Length}";
        if (LastChat!=key)
        {

            string[] phrases = ["belongs to the {0} group","has faction {0}","has the role {0}","is {0}"];
            var clues=s.Clues.Select((v,i)=>"The mysterious player "+string.Format(phrases[i],v)+".");
            var log=s.History.Select(x=>"Previous target: "+x).Concat(clues).ToList();
            if(log.Count>0) MiscUtils.AddSimpleSystemChat("<color=#C794FF>ENIGMA • PRIVATE</color>",string.Join("\n",log),true,true);
            LastChat=key;
        }
        if (OfferText.Length>0 && LastOptions!=s.Meeting)
        {

            MiscUtils.AddSimpleSystemChat(Polish?"<color=#C794FF>WYBIERZ ZADANIE</color>":"<color=#C794FF>CHOOSE ONE OBJECTIVE</color>",OfferText,true,true);
            LastOptions=s.Meeting;
        }
    }
    internal static int LastOptions;
    public static string Mark(PlayerControl p)
    {
        if (!Local || !p || p.AmOwner || MeetingHud.Instance || LobbyBehaviour.Instance ||
            TownOfUs.Patches.HudManagerPatches.CommsSaboActive()) return "";
        return " <size=60%>" + GroupLabel(p.PlayerId) + "</size>";
    }

    private static string GroupLabel(byte id) => View!.Warm.Contains(id)
        ? "<color=#FF9D59>Warm</color>" : "<color=#70D8FF>Cold</color>";

    private static readonly Dictionary<byte,TMPro.TextMeshPro> Labels = new();
    private static void ClearLabels()
    {
        foreach (var label in Labels.Values)
            if (label) UnityEngine.Object.Destroy(label.gameObject);
        Labels.Clear();
    }

    private static void UpdateLabels()
    {
        var hud = MeetingHud.Instance;
        if (!hud || !Local || !Open)
        {
            if (Labels.Count > 0) ClearLabels();
            return;
        }
        if (hud.playerStates == null) return;
        foreach (var area in hud.playerStates)
        {
            if (!area || !area.NameText || area.PlayerId == View!.Owner) continue;
            byte id = area.PlayerId;
            if (Labels.TryGetValue(id,out var existing) && existing && existing.transform.parent == area.transform) continue;
            if (existing) UnityEngine.Object.Destroy(existing!.gameObject);
            var label = UnityEngine.Object.Instantiate(area.NameText,area.transform);
            Labels[id] = label;
            label.name = "EnigmaGroup";
            label.rectTransform.pivot = new Vector2(.5f,.5f);
            label.rectTransform.sizeDelta = new Vector2(.52f,.15f);
            label.transform.localPosition = new Vector3(1.1f,-.18f,-3f);
            label.transform.localScale = Vector3.one;
            label.alignment = TMPro.TextAlignmentOptions.Center;
            label.color = Color.white;
            label.enableAutoSizing = false;
            label.fontSize = 1.05f;
            label.enableWordWrapping = false;
            label.text = GroupLabel(id);
            label.gameObject.SetActive(true);
        }
    }
}

[HarmonyPatch(typeof(TaskPanelBehaviour),nameof(TaskPanelBehaviour.SetTaskText))]
public static class EnigmaPanel
{
    internal static void Refresh()
    {
        var hud=HudManager.Instance;
        if (hud && hud.TaskPanel && hud.tasksString != null)
            hud.TaskPanel.SetTaskText(hud.tasksString.ToString());
    }

    [HarmonyPrefix] public static void Prefix(TaskPanelBehaviour __instance, ref string __0)
    {
        if (!HudManager.Instance || HudManager.Instance.TaskPanel != __instance) return;
        if (!EnigmaRuntime.Local || EnigmaRuntime.View is not {} s || s.Published) return;
        bool pl=EnigmaRuntime.Polish;
        var line=s.Active==Goal.None ? s.Stage==4 ? s.Clues.Length==4 ? "Reveal" : "Waiting for a target" : pl?"Wybierz zadanie na spotkaniu":"Choose an objective at the next meeting" :
            $"{EnigmaRuntime.Description(s.Active)} ({s.Count}/{Investigation.Need(s.Active)})";
        __0=$"<color=#C794FF>{(pl?"Zadanie Enigmy":"Enigma Objective")}:</color>\n{line}\n{(pl?"Postęp śledztwa":"Investigation Progress")}: {s.Stage}/4\n"+__0;
    }
}
