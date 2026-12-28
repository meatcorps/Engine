# Meatcorps.Engine

[![Publish NuGet](https://github.com/meatcorps/Engine/actions/workflows/nugetpublish.yml/badge.svg)](https://github.com/meatcorps/Engine/actions/workflows/nugetpublish.yml)

**Meatcorps.Engine is a code-first C# framework for arcade games, custom cabinets, and desktop tools.** Start with a Raylib scene, draw at a fixed resolution, and add controller mappings, CRT effects, or cabinet hardware as you need them. You can build and run a game entirely from your IDE or the command line.

The same lifecycle runs [Tailer](Meatcorps.Engine.Tailer/Program.cs), a desktop log viewer built with Silk.NET, OpenGL, Paper, and Origami. Its window, input, and rendering code live outside the shared engine core.

[Raylib notes](https://docs.meatcorps.nl/) · [Wiki](https://github.com/meatcorps/Engine/wiki) · [NuGet packages](https://www.nuget.org/packages?q=Meatcorps.Engine) · [Community](https://www.reddit.com/r/meatcorps/) · [MIT license](LICENSE)

![Meatcorps.Engine arcade preview](Assets/intropicture.png)

## Run an example

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) and open [Meatcorps.Engine.sln](Meatcorps.Engine.sln) or use the commands below. From the repository root, run the 2D example to see a 640 × 360 camera, bloom, CRT processing, and ImGui together.

```sh
cd Meatcorps.Engine.Raylib.Examples
dotnet run -f net10.0
```

Run each command from the project directory. [`CoreModule.Load()`](Meatcorps.Engine.Core/Modules/CoreModule.cs) sets the working directory to `AppContext.BaseDirectory`, so copy runtime assets to the build output and pass absolute paths for external files.

| To explore | Open the project and run `dotnet run -f net10.0` |
| --- | --- |
| 2D rendering, input, fonts, and sound effects | [Meatcorps.Engine.Raylib.Examples](Meatcorps.Engine.Raylib.Examples/Program.cs) |
| 3D cameras, R3D assets, and post-processing | [Meatcorps.Engine.RayLib.R3d.Examples](Meatcorps.Engine.RayLib.R3d.Examples/Program.cs) |
| A desktop application with its own OpenGL host | [Meatcorps.Engine.Tailer](Meatcorps.Engine.Tailer/Program.cs) |

Tailer accepts file paths as arguments. From its project directory in Bash or Zsh, try `dotnet run -f net10.0 -- "$PWD/../README.md"`. When several tabs are open, press **Left Shift twice** to open the tab switcher.

## Start a game

### Use a published template

The [Game Starter](Templates/Meatcorps.Game.GameStarter/Program.cs) includes input mappings, assets, audio, and post-processing.

```sh
dotnet new install Meatcorps.Engine.ProjectTemplates
dotnet new mcGameStarterTemplate -n MyGame -o MyGame
cd MyGame
dotnet run
```

For a single scene and game object, use `dotnet new mcBareBoneTemplate -n MyGame -o MyGame` instead. Both templates use NuGet packages. For the code in your checkout, use the example projects above.

### Build a scene in C#

Start with a .NET 10 console project and add `Meatcorps.Engine.RayLib` with `dotnet add package Meatcorps.Engine.RayLib --prerelease`. This example uses the lifecycle API in this repository. If your package exposes a different API, reference [the Raylib project](Meatcorps.Engine.RayLib/Meatcorps.Engine.RayLib.csproj) directly.

```csharp
using Meatcorps.Engine.Core.Modules;
using Meatcorps.Engine.Core.Storage.Data;
using Meatcorps.Engine.Logging.Module;
using Meatcorps.Engine.RayLib.Abstractions;
using Meatcorps.Engine.RayLib.Modules;
using Raylib_cs;

LoggingModule.Load();
CoreModule.Load();
BasicConfig.Load();

RayLibModule.Setup()
    .SetTitle("My Arcade Game")
    .SetInitialSize(1280, 720)
    .SetFixedSizeCamera(640, 360)
    .Load(new GameScene())
    .Run();

public sealed class GameScene : BaseScene
{
    protected override void OnInitialize() => AddGameObject(new TitleText());
    protected override void OnUpdate(float deltaTime) { }
    protected override void OnDispose() { }
}

public sealed class TitleText : BaseGameObject
{
    protected override void OnInitialize() { }
    protected override void OnUpdate(float deltaTime) { }
    protected override void OnDraw()
    {
        Raylib.DrawText("INSERT COIN", 32, 32, 24, Color.White);
        base.OnDraw();
    }

    protected override void OnDispose() { }
}
```

The camera keeps game coordinates at 640 × 360 while the window starts at twice that size. Add objects in [BaseScene.OnInitialize](Meatcorps.Engine.RayLib/Abstractions/BaseScene.cs) and put their behaviour in [BaseGameObject](Meatcorps.Engine.RayLib/Abstractions/BaseGameObject.cs). Calling `.Run()` blocks until shutdown. If an older template uses `using var _ = RayLibModule.Setup()`, remove the `using var _ =` prefix when using the current lifecycle API.

## How the engine runs

[RayLibModule](Meatcorps.Engine.RayLib/Modules/RayLibModule.cs) wires up the host, scene manager, render service, and dispatcher. Most games can stay in scenes and game objects. For a tool, a custom renderer, or a service, you can work directly with the lifecycle.

- **Hosts and tasks.** [PrimaryLifeCycleTaskWatcher](Meatcorps.Engine.LifeCycle/PrimaryLifeCycleTaskWatcher.cs) starts primary tasks, calls `SyncFrame()`, and updates background services. Each primary task owns its work and implements `Stop()`. The watcher disposes global services after the last primary task finishes.
- **Stages and profiles.** A host decides when to run each stage. Register callbacks by stage, priority, and profile. Use `*` for callbacks that should run across profiles. In the [Raylib host](Meatcorps.Engine.RayLib/Game/RaylibLifeCycleHost.cs), fixed steps run before variable updates, and `LateUpdate` and `PostRender` run in reverse priority order.
- **Loading.** The [loading monitor](Meatcorps.Engine.LifeCycle/Services/DispatcherHostLifeCycleMonitor.cs) switches to the `loading` profile during startup, dispatches registered resources, then restores the previous profile when the queue drains. Later work can run during gameplay or explicitly request the loading profile.
- **Rendering.** Register resources with `SetResource` and effects with `SetProcessing` before `Load`. The [2D example](Meatcorps.Engine.Raylib.Examples/Program.cs) shows how to combine a fixed camera, bloom, and a CRT frame. The [R3D example](Meatcorps.Engine.RayLib.R3d.Examples/Program.cs) uses the same setup with `Enable3D()` and a 3D camera.

## Find a module

| Area | Where to start |
| --- | --- |
| Shared services | [Core](Meatcorps.Engine.Core/README.md) provides object registration, configuration, and timing. [Logging](Meatcorps.Engine.Logging/README.md) configures Serilog. |
| Application loops | [LifeCycle](Meatcorps.Engine.LifeCycle/README.md) covers stage handles, profiles, and shutdown. Compare the [Silk.NET host](Meatcorps.Engine.Tailer/Host/SilkOpenGlLifecycleHost.cs) with the Raylib host. |
| Background work | [Jobs](Meatcorps.Engine.Jobs/README.md) covers worker jobs and cooperative game tasks. [Dispatcher](Meatcorps.Engine.Jobs/Dispatcher.cs) queues completion callbacks for the main update loop. |
| Node graphs | [Graph](Meatcorps.Engine.Graph/README.md) defines nodes, typed ports, connections, and persistence. [Graph.Instance](Meatcorps.Engine.Graph.Instance/README.md) creates runnable sessions and propagates values. |
| Entity systems | [TreeECS](Meatcorps.Engine.Ecs/README.md) provides component storage and queries for data-oriented gameplay. |
| Cabinet hardware | [Controllers](Meatcorps.Engine.Hardware.Controllers/README.md) and [ArduinoController](Meatcorps.Engine.Hardware.ArduinoController/README.md) connect input and hardware. [Arcade](Meatcorps.Engine.Arcade/README.md) handles multiplayer sessions and points. |
| Asset packaging | [Assets](Meatcorps.Engine.Assets/README.md) and the [packager](Meatcorps.Engine.Assets.Packager) support packaged game resources. |
| Streaming | [RayLib.Stream](Meatcorps.Engine.RayLib.Stream/README.md) documents experimental macOS RTSP streaming and its native requirements. |

## Development

The [shared build settings](Directory.Build.props) list .NET 8 and .NET 10. Individual projects can specify their own targets. Run the graph and ECS tests from the repository root.

```sh
dotnet test Meatcorps.Engine.Graph.Tests -f net10.0
dotnet test Meatcorps.Engine.Ecs.Tests -f net10.0
```

## Audio policy

The public repository uses placeholder audio in `Assets/PlaceHolders/`. Keep licensed music and effects local in `Assets/Music/` and `Assets/SoundFX/`. The audio loaders fall back to `music.mp3` or `sound.wav` in the placeholder directory for missing files. To cover unmapped enum values too, call `UsePlaceHoldersForMissingFiles()` on the music or sound resource, as shown for sound effects in the [2D example](Meatcorps.Engine.Raylib.Examples/Program.cs).
