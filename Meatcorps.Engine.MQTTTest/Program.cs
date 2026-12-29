using System.Runtime.Loader;
using Meatcorps.Engine.Core.Modules;
using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.Core.Storage.Data;
using Meatcorps.Engine.Logging.Module;
using Meatcorps.Engine.MQTT.Enums;
using Meatcorps.Engine.MQTT.Modules;
using Meatcorps.Engine.MQTTTest;
using Meatcorps.Engine.Signals.Data;
using Microsoft.Extensions.Logging;

LoggingModule.Load();
CoreModule.Load();
BasicConfig.Load();

var logger = LoggingService.GetLogger<Program>();

MQTTModule.Load()
    .RegisterComplexObject("arcade/test", true, false, new TestObject
    {
        Test = "Hello world2!",
        Value = 100.0f
    })
    .Create();

var obj = new SignalValue<TestObject, MQTTGroup>(MQTTGroup.Exchange, "arcade/test");
logger.LogInformation("Start value: {Data}", obj.Value.Test);
obj.ValueChanged += (value) => logger.LogInformation("ValueChanged! {Data}", value.Test);
obj.IncomingValue += (value) => logger.LogInformation("Incoming! {Data}", value.Test);
var running = true;

Console.CancelKeyPress += (_, _) =>
{
    running = false;
};

AssemblyLoadContext.Default.Unloading += _ =>
{
    running = false;
};

AppDomain.CurrentDomain.ProcessExit += (_, _) =>
{
    running = false;
};

logger.LogInformation("Added hallow!");
obj.Value.List.Add("Hellow!");
await Task.Delay(2000);
obj.Value.List.Add("Hellow3!");
await Task.Delay(2000);
obj.Value.List.Add("Hellow4!");
logger.LogInformation("Added!");
await Task.Delay(2000);
obj.Push();
logger.LogInformation("Pushed!");
while (running)
{
    if (obj.Value != null)
        logger.LogInformation(">" + obj.Value.Test);
    else
        logger.LogInformation("> Empty value.");
    await Task.Delay(1000);
}

await Task.Delay(10000);
GlobalObjectManager.ObjectManager.Dispose();    
    