using System.Runtime.InteropServices;
using Meatcorps.Engine.Core.ObjectManager;
using Microsoft.Extensions.Logging;
using Raylib_cs;

namespace Meatcorps.Engine.RayLib.Providers;

public class RaylibLog
{
    private static ILogger<RaylibLog> _logger;
    
    public RaylibLog()
    {
        _logger = LoggingService.GetLogger<RaylibLog>();
        unsafe
        {
            Raylib.SetTraceLogCallback(&LogCustom);
        }
    }
    
    [UnmanagedCallersOnly(CallConvs = new[] { typeof(System.Runtime.CompilerServices.CallConvCdecl) })]
    private static unsafe void LogCustom(int logLevel, sbyte* text, sbyte* args)
    {
        var message = Raylib_cs.Logging.GetLogMessage(new IntPtr(text), new IntPtr(args));
        
        var convertedLogLevel = (TraceLogLevel)logLevel switch
        {
            TraceLogLevel.All => LogLevel.Trace,
            TraceLogLevel.Trace => LogLevel.Trace,
            TraceLogLevel.Debug => LogLevel.Debug,
            TraceLogLevel.Info => LogLevel.Information,
            TraceLogLevel.Warning => LogLevel.Warning,
            TraceLogLevel.Error => LogLevel.Error,
            TraceLogLevel.Fatal => LogLevel.Critical,
            TraceLogLevel.None => LogLevel.None,
            _ => LogLevel.Information
        };
        
        _logger.Log(convertedLogLevel, message);
    }
}