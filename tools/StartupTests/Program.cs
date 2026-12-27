using System.Reflection;
using System.Text.Json;
using TouMarmo.Modules.Performance;
class Role{public virtual int Team=>0;public virtual int Alignment=>0;}
class Crew:Role{public override int Team=>1;public override int Alignment=>2;}
class Enemy:Role{public override int Team=>3;public override int Alignment=>4;}
class Program
{
 static int n;
 static void Check(bool value,string label){n++;if(!value)throw new Exception(label);}
 static void Main()
 {
  var rng = new Random(17);
  foreach (var size in new[]{0,1,2,3,5,15,30})
  foreach (var bias in new[]{0d,0.5d,0.99d,1d})
  foreach (var seats in new[]{1,2,3,5})
  {
   var pool = Enumerable.Range(0,size).ToList();
   var picks = TouMarmo.Modules.BiasedSelection.Pick(pool,seats,x=>x!=0,bias,rng);
   Check(picks.Count==Math.Min(size,seats) && picks.Distinct().Count()==picks.Count &&
     pool.SequenceEqual(Enumerable.Range(0,size)) && (bias!=1 || size==0 || picks[0]==0),"bounded role draw");
  }
  UnityEngine.Application.Calls.Clear();StartupLogging.Configure(false);
  Check(UnityEngine.Application.Calls.Count==0,"Opt-out preserves every Unity logging setting");
  StartupLogging.Configure(true);
  Check(UnityEngine.Application.Calls.SequenceEqual(new[]{(UnityEngine.LogType.Log,UnityEngine.StackTraceLogType.None)}),"Only informational trace capture disabled; errors/warnings/exceptions never modified");
  var local=typeof(Program).Assembly;var core=typeof(string).Assembly;int reads=0;
  var cache=new AssemblyTypeCache(a=>{reads++;return a.GetTypes();});
  var first=cache.TypesFrom(new[]{local,local}).ToArray();
  Check(reads==1&&cache.Scans==1,"Integrated role and mod types scan the same assembly once");
  Check(first.SequenceEqual(local.GetTypes()),"Original metadata order retained");
  var second=cache.TypesFrom(new[]{local,local}).ToArray();
  Check(reads==1&&second.SequenceEqual(first),"Later Harmony target discovery reuses the type array");
  cache.TypesFrom(new[]{local,core,core}).ToArray();Check(reads==2,"Distinct native assembly still scanned");
  foreach(var name in new[]{"Team","Alignment"})
  {
   MethodInfo[] Targets(IEnumerable<Type> types)=>types.Where(t=>typeof(Role).IsAssignableFrom(t)).Select(t=>t.GetProperty(name,BindingFlags.Instance|BindingFlags.Public|BindingFlags.DeclaredOnly)?.GetMethod).OfType<MethodInfo>().ToArray();
   var old=Targets(new[]{local,local}.SelectMany(a=>a.GetTypes()));var current=Targets(first);
   Check(old.ToHashSet().SetEquals(current),name+" target set unchanged");
   Check(current.Length==current.Distinct().Count(),name+" target methods unique");
   Check(old.Length==current.Length*2,"Fixture reproduces duplicate integrated assemblies");
  }
  cache.Clear();cache.TypesFrom(new[]{local}).ToArray();Check(reads==3,"Startup cache releases arrays after patching");
  var oldPath=Environment.GetEnvironmentVariable("MTOU_STARTUP_METRICS");var path=Path.Combine(Path.GetTempPath(),"mtou-startup-"+Guid.NewGuid().ToString("N")+".json");
  try
  {
   Environment.SetEnvironmentVariable("MTOU_STARTUP_METRICS",path);var scope=StartupTimings.Begin("test");scope.Dispose();scope.Dispose();
   StartupTimings.Record("patch:fast",1);StartupTimings.Record("patch:slow",300);var lines=new List<string>();StartupTimings.Report(lines.Add);
   using var json=JsonDocument.Parse(File.ReadAllText(path));var entries=json.RootElement.EnumerateArray().ToArray();
   Check(entries.Count(e=>e.GetProperty("Stage").GetString()=="test")==1,"Disposal records once even with explicit flush in an iterator");
   Check(entries.All(e=>e.GetProperty("Milliseconds").GetDouble()>=0),"Durations nonnegative");
   Check(lines.All(s=>!s.Contains("patch:fast"))&&lines.Any(s=>s.Contains("patch:slow")),"Logging reports slow patches without per-patch spam");
  }
  finally{Environment.SetEnvironmentVariable("MTOU_STARTUP_METRICS",oldPath);if(File.Exists(path))File.Delete(path);}
  Console.WriteLine($"PASS {n} startup reflection/timing checks; no game process launched by this test.");
 }
}

namespace UnityEngine {
 public enum LogType {Error,Assert,Warning,Log,Exception}
 public enum StackTraceLogType {None,ScriptOnly,Full}
 public static class Application {public static readonly List<(LogType,StackTraceLogType)> Calls=new();public static void SetStackTraceLogType(LogType type,StackTraceLogType trace)=>Calls.Add((type,trace));}
}
