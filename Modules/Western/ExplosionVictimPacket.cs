using System.Globalization;
namespace TouMarmo.Modules.Western;

// Reactor's installed MethodRpc serializer supports strings, not byte[].
public static class ExplosionVictimPacket
{
    public static string Encode(IEnumerable<byte> victims)=>string.Join(",",victims.Distinct().Select(id=>id.ToString(CultureInfo.InvariantCulture)));
    public static bool TryDecode(string? payload,out byte[] victims)
    {
        victims=Array.Empty<byte>();
        if(payload==null||payload.Length>1024)return false;
        if(payload.Length==0)return true;
        var result=new List<byte>();var unique=new HashSet<byte>();
        foreach(var token in payload.Split(','))
        {
            if(!byte.TryParse(token,NumberStyles.None,CultureInfo.InvariantCulture,out var id)||!unique.Add(id))return false;
            result.Add(id);
        }
        victims=result.ToArray();return true;
    }
}
