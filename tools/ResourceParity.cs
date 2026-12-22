using System.Buffers.Binary;
using System.Collections.Immutable;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text.Json;

if(args.Length is not (3 or 4))throw new ArgumentException("Expected baseline.dll optimized.dll report-directory [same-resources]");
using var before=new AssemblyImage(args[0]);
using var after=new AssemblyImage(args[1]);
var output=Path.GetFullPath(args[2]);Directory.CreateDirectory(output);
var allowedRemoved=new HashSet<string>{
    "TownOfUs.Resources.tou-assets-android.bundle",
    "TownOfUs.Resources.legacy-assets-android.bundle"
};
if(args.Length==4 && args[3]=="same-resources")allowedRemoved.Clear();
var removed=before.Resources.Keys.Except(after.Resources.Keys).ToArray();
if(!removed.ToHashSet().SetEquals(allowedRemoved))throw new Exception("Unexpected missing resources: "+string.Join(",",removed));
if(after.Resources.Keys.Except(before.Resources.Keys).Any())throw new Exception("Unexpected new embedded resources");
var pngs=new List<object>();int identical=0;
foreach(var name in after.Resources.Keys)
{
    var a=before.Data(name);var b=after.Data(name);
    if(a.SequenceEqual(b)){identical++;continue;}
    if(!name.EndsWith(".png",StringComparison.OrdinalIgnoreCase))throw new Exception("Non-PNG resource changed: "+name);
    string id=pngs.Count.ToString("D4");
    File.WriteAllBytes(Path.Combine(output,id+".before.png"),a.ToArray());
    File.WriteAllBytes(Path.Combine(output,id+".after.png"),b.ToArray());
    pngs.Add(new{name,id,before=a.Length,after=b.Length});
}
if(before.Metadata.MethodDefinitions.Count!=after.Metadata.MethodDefinitions.Count)throw new Exception("Methods added or removed");
int methods=0;
foreach(var handle in before.Metadata.MethodDefinitions)
{
    var a=before.Metadata.GetMethodDefinition(handle);
    var b=after.Metadata.GetMethodDefinition(handle);
    if(before.Metadata.GetString(a.Name)!=after.Metadata.GetString(b.Name) ||
       a.Attributes!=b.Attributes || a.ImplAttributes!=b.ImplAttributes ||
       !before.Metadata.GetBlobBytes(a.Signature).SequenceEqual(after.Metadata.GetBlobBytes(b.Signature)))
        throw new Exception("Method signature changed");
    if((a.RelativeVirtualAddress==0)!=(b.RelativeVirtualAddress==0))throw new Exception("Method body availability changed");
    if(a.RelativeVirtualAddress==0)continue;
    var aa=before.Pe.GetMethodBody(a.RelativeVirtualAddress);
    var bb=after.Pe.GetMethodBody(b.RelativeVirtualAddress);
    if(!aa.GetILBytes()!.SequenceEqual(bb.GetILBytes()!) || aa.MaxStack!=bb.MaxStack ||
       aa.LocalVariablesInitialized!=bb.LocalVariablesInitialized || aa.LocalSignature!=bb.LocalSignature ||
       !aa.ExceptionRegions.Select(Region).SequenceEqual(bb.ExceptionRegions.Select(Region)))
        throw new Exception("Method implementation changed: "+before.Metadata.GetString(a.Name));
    methods++;
}
File.WriteAllText(Path.Combine(output,"manifest.json"),JsonSerializer.Serialize(new{identicalResources=identical,verifiedMethods=methods,removed,pngs},new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine($"PASS {methods} identical IL method bodies; {identical} unchanged resources; {pngs.Count} PNG pairs exported; verified permitted resource exclusions.");
static object Region(ExceptionRegion x)=>(x.Kind,x.TryOffset,x.TryLength,x.HandlerOffset,x.HandlerLength,x.FilterOffset,x.CatchType);
sealed class AssemblyImage:IDisposable
{
    readonly FileStream stream;
    readonly ImmutableArray<byte> bytes;
    public PEReader Pe{get;}
    public MetadataReader Metadata{get;}
    public Dictionary<string,(int Offset,int Length)> Resources{get;}=new(StringComparer.Ordinal);
    public AssemblyImage(string path)
    {
        stream=File.OpenRead(path);Pe=new PEReader(stream);Metadata=Pe.GetMetadataReader();
        var directory=Pe.PEHeaders.CorHeader!.ResourcesDirectory;
        bytes=Pe.GetSectionData(directory.RelativeVirtualAddress).GetContent(0,directory.Size);
        foreach(var handle in Metadata.ManifestResources)
        {
            var r=Metadata.GetManifestResource(handle);
            if(!r.Implementation.IsNil)throw new Exception("Unexpected linked resource");
            int offset=checked((int)r.Offset);
            int length=BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(offset,4));
            Resources.Add(Metadata.GetString(r.Name),(offset+4,length));
        }
    }
    public ReadOnlySpan<byte> Data(string name){var r=Resources[name];return bytes.AsSpan(r.Offset,r.Length);}
    public void Dispose(){Pe.Dispose();stream.Dispose();}
}
