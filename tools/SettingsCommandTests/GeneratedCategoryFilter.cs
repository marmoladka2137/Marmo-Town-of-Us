using MiraAPI.Roles;using MiraAPI.Patches.Options;using TouMarmo.Modules.Settings;using UnityEngine;
namespace TouMarmo.Patches;
public static class ExtractedCategoryFilter {
 public enum RoleOriginFilter{All,TownOfUsMira,MarmoTownOfUs}
 public sealed class RoleEntry{public CategoryHeaderMasked? Header;public RoleOptionSetting Setting=null!;public int Order;public bool Marmo,Tou;}
 private const string MarmoHeaderName="MarmoGroupHeader";
 public static RoleOriginFilter _filter;public static string _roleSearch="";
 private static bool hiddenGroupsWarning;
 private static readonly System.Reflection.PropertyInfo? HiddenRoleGroupsProperty=HarmonyLib.AccessTools.Property(typeof(RoleSettingMenuPatches),"RoleGroupHidden");
 private static TestLog Log=new();
public static List<object> OrderGrouped(List<RoleEntry> filtered, Transform container)
    {
        var rows = new List<object>();
        var remaining = new List<RoleEntry>(filtered);
        var ownedHeaders=remaining.Where(x=>x.Header!=null).Select(x=>x.Header!.GetInstanceID()).ToHashSet();
        // A collapsed native category intentionally has NO role rows. Its
        // clickable header must be retained independently of the visible rows.
        var collapsed=container.GetComponentsInChildren<CategoryHeaderMasked>(true)
            .Where(h=>h&&!h.name.StartsWith(MarmoHeaderName,StringComparison.Ordinal)&&KeepCollapsedHeader(h))
            .Select(h=>h.GetInstanceID()).ToHashSet();
        var categories = container.GetComponentsInChildren<CategoryHeaderMasked>(true)
            .Where(h=>h&&(ownedHeaders.Contains(h.GetInstanceID())||collapsed.Contains(h.GetInstanceID())))
            .OrderBy(h => h.transform.GetSiblingIndex())
            .ToList();

        // In MToU mode, categories that contain at least one Marmo role go first.
        if (_filter == RoleOriginFilter.MarmoTownOfUs)
        {
            var marmoCategories = categories.Where(c => remaining.Any(x => x.Header != null && x.Header.GetInstanceID() == c.GetInstanceID() && x.Marmo)).ToList();
            var otherCategories = categories.Where(c => !marmoCategories.Contains(c)).ToList();
            categories = marmoCategories.Concat(otherCategories).ToList();
        }

        foreach (var header in categories)
        {
            var roles = remaining
                .Where(x => x.Header != null && x.Header.GetInstanceID() == header.GetInstanceID())
                .OrderBy(x => _filter == RoleOriginFilter.MarmoTownOfUs ? (x.Marmo ? 0 : 1) : 0)
                .ThenBy(x => x.Order)
                .ToList();

            if (roles.Count == 0&&!collapsed.Contains(header.GetInstanceID())) continue;

            rows.Add(header);
            foreach (var role in roles) rows.Add(role.Setting);
        }

        // Roles without any owning header (unexpected) stay visible at the end.
        foreach (var entry in remaining.Where(x => x.Header == null).OrderBy(x => x.Order))
        {
            rows.Add(entry.Setting);
        }

        return rows;
    }
public static bool KeepCollapsedHeader(CategoryHeaderMasked header)
    {
        if(!header.GetComponent<PassiveButton>())return false;
        string query=_roleSearch.Trim();
        var groups=HiddenRoleGroupsProperty?.GetValue(null) as Dictionary<RoleOptionsGroup,bool>;
        if(groups==null)
        {
            if(!hiddenGroupsWarning){hiddenGroupsWarning=true;Log.LogWarning("Native role fold state unavailable; retaining empty clickable headers while search is clear.");}
            return SettingsCategoryRules.KeepCollapsed(true,false,false,query.Length>0);
        }
        string title=(header.Title?.text??"").WithoutRichText().Trim();
        foreach(var pair in groups)
        {
            if(!string.Equals(MiraLocaleManager.Get(pair.Key.Name).WithoutRichText().Trim(),title,StringComparison.OrdinalIgnoreCase))continue;
            bool matches=CustomRoleManager.AllRoles.Any(role=>role is ICustomRole custom&&custom.RoleOptionsGroup==pair.Key&&
                !custom.Configuration.HideSettings&&custom.VisibleInSettings()&&CustomRoleUtils.CanSpawnOnCurrentMode(role)&&
                (_filter==RoleOriginFilter.All||_filter==RoleOriginFilter.MarmoTownOfUs&&IsMarmoRole(role)||
                    _filter==RoleOriginFilter.TownOfUsMira&&IsTownOfUsMiraRole(role))&&
                (query.Length==0||role.GetRoleName().WithoutRichText().IndexOf(query,StringComparison.OrdinalIgnoreCase)>=0));
            return SettingsCategoryRules.KeepCollapsed(pair.Value,true,matches,query.Length>0);
        }
        // Do not turn an otherwise valid native fold control into a dead end
        // if a third-party plugin supplies a nonstandard/duplicate header name.
        return SettingsCategoryRules.KeepCollapsed(true,false,false,query.Length>0);
    }
public static bool IsMarmoRole(RoleBehaviour role)
    {
        try
        {
            var ns = role.GetType().Namespace ?? string.Empty;
            return ns.StartsWith("TouMarmo", StringComparison.Ordinal);
        }
        catch
        {
            return false;
        }
    }
public static bool IsTownOfUsMiraRole(RoleBehaviour role)
    {
        try
        {
            var ns = role.GetType().Namespace ?? string.Empty;
            return ns.StartsWith("TownOfUs", StringComparison.Ordinal);
        }
        catch
        {
            return false;
        }
    }
}