// See https://aka.ms/new-console-template for more information

using Meatcorps.Engine.Core.Modules;
using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.Core.Storage.Data;
using Meatcorps.Engine.Core.Storage.Services;
using Meatcorps.Engine.Jobs;
using Meatcorps.Engine.LifeCycle;
using Meatcorps.Engine.LifeCycle.Config;
using Meatcorps.Engine.Logging.Module;
using Meatcorps.Engine.Tailer;
using Meatcorps.Engine.Tailer.Application;
using Meatcorps.Engine.Tailer.Application.Menu;
using Meatcorps.Engine.Tailer.Driver;
using Meatcorps.Engine.Tailer.Host;
using Meatcorps.Engine.Tailer.Providers;
using Meatcorps.Engine.Tailer.Rendering;
using Prowl.OrigamiUI;
using Prowl.Scribe;

LoggingModule.Load();
CoreModule.Load();
BasicConfig.Load();

using var stream = File.OpenRead("Assets/Fonts/unscii-16.ttf");
var font = new FontFile(stream);

Origami.Root.Font = font;
Origami.Root.FontMedium = font;
Origami.Root.FontSemiBold = font;
Origami.Root.FontBold = font;
Origami.Root.FontMono = font;

var runner = GlobalObjectManager.ObjectManager.Register(new PrimaryLifeCycleTaskWatcher());
var host = new SilkOpenGlLifecycleHost(new HostConfigFromFile(new HostConfig()));
GlobalObjectManager.ObjectManager.Register(new Dispatcher());

GlobalObjectManager.ObjectManager.Register(host);
GlobalObjectManager.ObjectManager.Register<HostLifeCycleBase>(host);
GlobalObjectManager.ObjectManager.RegisterList<TailerApplication>();

GlobalObjectManager.ObjectManager.Register(new PaperDriver());
GlobalObjectManager.ObjectManager.Register(new PaperInputDriver());
GlobalObjectManager.ObjectManager.Register(new ClearBufferRenderer());
GlobalObjectManager.ObjectManager.Register(new DockManager());
GlobalObjectManager.ObjectManager.Register(new TailerFileDropProvider());
var fileHandler = GlobalObjectManager.ObjectManager.Register(new TailerFileHandler());
GlobalObjectManager.ObjectManager.Register(new QuickTabOpener());
GlobalObjectManager.ObjectManager.Register(new FileMenu());
GlobalObjectManager.ObjectManager.Register(new IconProvider("Assets/icon.png"));

if (args.Length > 0)
{
    foreach (var arg in args)
    {
        fileHandler.Open(arg);
    }
}

await runner.Run();