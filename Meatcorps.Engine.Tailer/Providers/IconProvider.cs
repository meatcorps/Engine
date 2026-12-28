using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.LifeCycle;
using Meatcorps.Engine.LifeCycle.Data;
using Silk.NET.Core;
using Silk.NET.Windowing;
using StbImageSharp;

namespace Meatcorps.Engine.Tailer.Providers;

public class IconProvider
{
    private readonly string _icon;
    private readonly HostLifeCycleBase _host;
    private readonly LifeCycleStageHandle[] _handles;

    public IconProvider(string icon)
    {
        _icon = icon;
        _host = GlobalObjectManager.ObjectManager.Get<HostLifeCycleBase>()!;

        _handles =
        [
            _host.Register(DefaultLifeCycleStages.PostInitialization, Initialize, 10, "*", true),
        ];
    }

    private void Initialize(float obj)
    {
        if (!OperatingSystem.IsMacOS())
        {
            using var stream = File.OpenRead(_icon);
            var image = ImageResult.FromStream(stream, ColorComponents.RedGreenBlueAlpha);

            var icon = new RawImage(image.Width, image.Height, image.Data);
            _host.ServiceContainer.Get<IWindow>()!.SetWindowIcon(ref icon);
        } else 
            MacWindowUtil.SetApplicationIcon(_icon);
    }
}