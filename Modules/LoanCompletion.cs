namespace TouMarmo.Modules;

public enum LoanCompletionMode
{
    EndGameAndWin,
    WinWithOthers,
    Nothing
}

public static class LoanCompletion
{
    public static bool GrantsWin(LoanCompletionMode mode) =>
        mode is LoanCompletionMode.EndGameAndWin or LoanCompletionMode.WinWithOthers;
    public static bool EndsGame(LoanCompletionMode mode) => mode == LoanCompletionMode.EndGameAndWin;
}
