using System.Diagnostics;
using System.Text.Json;
namespace TouMarmo.Modules.Performance;

public static class StartupTimings
{
 public sealed record Entry(string Stage,double Milliseconds);
 private static readonly List<Entry> entries=new();
 public static IDisposable Begin(string stage)=>new Measurement(stage);
 public static void Record(string stage,double milliseconds)=>entries.Add(new(stage,milliseconds));
 public static void Report(Action<string> log)
 {
  foreach(var entry in entries.Where(e=>!e.Stage.StartsWith("patch:")||e.Milliseconds>=250)
    .OrderByDescending(e=>e.Milliseconds).Take(8))
   log($"Startup timing: {entry.Stage}: {entry.Milliseconds:F0} ms");
  var path=Environment.GetEnvironmentVariable("MTOU_STARTUP_METRICS");
  if(string.IsNullOrWhiteSpace(path))return;
  try{File.WriteAllText(path,JsonSerializer.Serialize(entries,new JsonSerializerOptions{WriteIndented=true}));}
  catch(IOException e){log("Startup timing report could not be written: "+e.Message);}
  catch(UnauthorizedAccessException e){log("Startup timing report could not be written: "+e.Message);}
 }
 private sealed class Measurement(string stage):IDisposable
 {
  private readonly Stopwatch watch=Stopwatch.StartNew();
  private bool disposed;
  public void Dispose(){if(disposed)return;disposed=true;Record(stage,watch.Elapsed.TotalMilliseconds);}
 }
}
