using System.Reflection;
namespace TouMarmo.Modules.Performance;

/// <summary>Shared only while Harmony discovers targets; released after patching.</summary>
public sealed class AssemblyTypeCache(Func<Assembly,Type[]>? readTypes=null)
{
 private readonly Dictionary<Assembly,Type[]> cache=new();
 private readonly Func<Assembly,Type[]> loader=readTypes??(assembly=>assembly.GetTypes());
 public int Scans {get;private set;}
 public IEnumerable<Type> TypesFrom(IEnumerable<Assembly> sources)
 {
  foreach(var assembly in sources.Distinct())
  {
   if(!cache.TryGetValue(assembly,out var types))
   {
    types=loader(assembly);cache.Add(assembly,types);Scans++;
   }
   foreach(var type in types)yield return type;
  }
 }
 public void Clear()=>cache.Clear();
}

public static class StartupReflection
{
 private static readonly AssemblyTypeCache cache=new();
 public static IEnumerable<Type> TypesFrom(params Assembly[] sources)=>cache.TypesFrom(sources);
 public static void Clear()=>cache.Clear();
}
