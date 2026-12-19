using System.Globalization;
using System.Text;

namespace TouMarmo.Modules.Settings;

public readonly record struct RoleEnableRequest(string Name,int Count,int Chance);
public static class RoleCommandSyntax
{
    public const string Usage="Usage: /role <role name> [count] [chance]. Example: /role Time Lord 1 100";
    public static bool Recognizes(string text)
    {
        string command=text.Trim().Split((char[]?)null,StringSplitOptions.RemoveEmptyEntries).FirstOrDefault()??"";
        return command.Equals("/role",StringComparison.OrdinalIgnoreCase)||command.Equals("/enablerole",StringComparison.OrdinalIgnoreCase);
    }
    public static bool TryParse(string text,out RoleEnableRequest request,out string error)
    {
        request=default;error=Usage;
        var tokens=text.Trim().Split((char[]?)null,StringSplitOptions.RemoveEmptyEntries);
        if(!Recognizes(text)||tokens.Length<2)return false;
        var args=tokens.Skip(1).ToList();int count=1,chance=100;
        if(args.Count>1&&int.TryParse(args[^1].TrimEnd('%'),NumberStyles.Integer,CultureInfo.InvariantCulture,out int last))
        {
            args.RemoveAt(args.Count-1);count=last;
            if(args.Count>1&&int.TryParse(args[^1],NumberStyles.Integer,CultureInfo.InvariantCulture,out int before))
            {args.RemoveAt(args.Count-1);count=before;chance=last;}
        }
        string name=string.Join(" ",args).Trim().Trim('"').Trim();
        if(string.IsNullOrEmpty(name))return false;
        if(count<1){error="Role count must be at least 1.";return false;}
        if(chance<1||chance>100){error="Role chance must be between 1 and 100%.";return false;}
        request=new(name,count,chance);error="";return true;
    }
    public static string Key(string value)=>string.Concat(value.Normalize(NormalizationForm.FormD)
        .Where(c=>CharUnicodeInfo.GetUnicodeCategory(c)!=UnicodeCategory.NonSpacingMark&&char.IsLetterOrDigit(c)))
        .ToLowerInvariant();
}
