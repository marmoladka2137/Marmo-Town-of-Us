namespace TouMarmo.Modules.Settings;

public static class SettingsCategoryRules
{
    public static bool KeepCollapsed(bool collapsed,bool knownGroup,bool hasMatchingMembers,bool hasQuery)=>
        collapsed&&(knownGroup?hasMatchingMembers:!hasQuery);
}
