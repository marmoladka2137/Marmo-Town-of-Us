using UnityEngine;
namespace TouMarmo.Modules.Performance;

public static class StartupLogging
{
 public static void Configure(bool reduceInformationalStackTraces)
 {
  if(!reduceInformationalStackTraces)return;
  // Capturing a stack for every ordinary loading message is expensive, especially
  // when an online service retries each frame. Keep the messages and leave all
  // warning/error/exception stack-trace settings untouched.
  Application.SetStackTraceLogType(LogType.Log,StackTraceLogType.None);
 }
}
