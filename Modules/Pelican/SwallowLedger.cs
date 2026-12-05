namespace TouMarmo.Modules.Pelican;
// Per-round membership is independent of a victim's later death or disconnect.
// A successful swallow can never be counted twice in the same round.
public sealed class SwallowLedger
{
 private readonly HashSet<byte> players=new();
 public int Count=>players.Count;
 public bool Contains(byte id)=>players.Contains(id);
 public bool Add(byte id)=>players.Add(id);
 public byte[] Resolve(bool ownerAlive,int required)=>ownerAlive&&Count>=Math.Max(1,required)?players.ToArray():Array.Empty<byte>();
 public void Clear()=>players.Clear();
}
