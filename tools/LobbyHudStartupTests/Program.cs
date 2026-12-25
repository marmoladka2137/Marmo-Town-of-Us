global using static TestLog;
using System.Collections;
using TouMarmo.Patches;
using UnityEngine;

var checks = 0;
var started = 0;
var finished = 0;
var disposed = 0;

void Check(bool value, string message)
{
    checks++;
    if (!value) throw new Exception(message);
}

IEnumerator Upstream(bool yieldsAgain = false)
{
    try
    {
        yield return new WaitUntil();
        started++;
        if (yieldsAgain) yield return null;
        finished++;
    }
    finally { disposed++; }
}

HudManager SetScene(bool ready)
{
    Time.unscaledTime = 0;
    GameManager.Instance = null;
    HudManager.Instance = new HudManager();
    HudManager.Instance.transform.Ready = ready;
    return HudManager.Instance;
}

var hud = SetScene(false);
var startup = LobbyHudStartupPatch.WaitForHud(hud, Upstream());
Check(startup.MoveNext() && started == 0, "Stock wait replaced by a frame yield");
GameManager.Instance = new GameManager();
Check(startup.MoveNext() && started == 0, "Game manager alone is not enough");
hud.transform.Ready = true;
Check(!startup.MoveNext() && finished == 1 && disposed == 1, "Original runs once when HUD is complete");

hud = SetScene(true);
GameManager.Instance = new GameManager();
startup = LobbyHudStartupPatch.WaitForHud(hud, Upstream(true));
Check(startup.MoveNext() && startup.MoveNext() && started == 2, "Original keeps its extra frame yield");
GameManager.Instance = null;
Check(!startup.MoveNext() && finished == 1 && disposed == 2, "Destroyed manager cancels before the next original step");

hud = SetScene(false);
startup = LobbyHudStartupPatch.WaitForHud(hud, Upstream());
Check(startup.MoveNext(), "Unready HUD initially waits");
HudManager.Instance = new HudManager();
Check(!startup.MoveNext() && started == 2 && disposed == 3, "Old HUD cannot resume in a new scene");

hud = SetScene(false);
startup = LobbyHudStartupPatch.WaitForHud(hud, Upstream());
Check(startup.MoveNext(), "Incomplete lobby waits");
Time.unscaledTime = 11;
Check(!startup.MoveNext() && started == 2 && disposed == 4, "Missing dependencies time out and clean up");
Check(TestLog.Warnings.Count == 3, "Each aborted initialization records its cause once");

hud = SetScene(false);
startup = LobbyHudStartupPatch.WaitForHud(hud, Upstream());
Check(startup.MoveNext(), "HUD waits during connection setup");
LobbyHudStartupPatch.CancelPendingInitialization();
GameManager.Instance = new GameManager();
hud.transform.Ready = true;
Check(!startup.MoveNext() && started == 2 && disposed == 5, "Disconnect cancels pending initialization even if the old HUD becomes ready");
startup = LobbyHudStartupPatch.WaitForHud(hud, Upstream());
Check(startup.MoveNext() && !startup.MoveNext() && finished == 2, "A new connection can initialize normally after a disconnect");

Console.WriteLine($"PASS {checks} HUD startup lifecycle checks.");
