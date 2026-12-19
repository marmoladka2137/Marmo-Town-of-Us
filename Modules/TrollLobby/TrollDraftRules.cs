namespace TouMarmo.Modules.TrollLobby;

public static class TrollDraftRules
{
    public static bool KeepKnownPick(bool privateDraft, ushort receivedRole, bool alreadyPicked, ushort knownRole) =>
        privateDraft && receivedRole == 0 && alreadyPicked && knownRole != 0;
}
