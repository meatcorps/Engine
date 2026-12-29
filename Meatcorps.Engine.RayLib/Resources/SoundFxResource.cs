using System.Collections.Concurrent;
using Meatcorps.Engine.Core.Extensions;
using Meatcorps.Engine.Core.Interfaces.Config;
using Meatcorps.Engine.Core.Interfaces.Services;
using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.Core.Storage.Data;
using Meatcorps.Engine.Jobs;
using Meatcorps.Engine.LifeCycle.Interfaces;
using Meatcorps.Engine.RayLib.Audio;
using Meatcorps.Engine.RayLib.Interfaces;
using Microsoft.Extensions.Logging;

namespace Meatcorps.Engine.RayLib.Resources;

public class SoundFxResource<T> : IAfterInitialize, IAudioInitNeeded where T : struct, Enum
{
    private readonly ConcurrentBag<string> _done = new();
    private readonly int _poolSize;
    private readonly Dictionary<T, string> _sound = new();
    private float _masterVolume;
    private string _name;
    private readonly ILogger<SoundFxResource<T>> _logger;

    public SoundFxResource(int poolSize = 4, string name = "SoundFx", float masterVolume = 1f)
    {
        _poolSize = poolSize;
        _name = name;
        var config = GlobalObjectManager.ObjectManager.Get<IUniversalConfig>() ?? new BasicConfig();
        _masterVolume = config.GetOrDefault("Audio", "SoundFxVolume", 1f);
        if (!masterVolume.EqualsSafe(1f))
            _masterVolume = masterVolume;
        
        _logger = LoggingService.GetLogger<SoundFxResource<T>>();
    }

    public int TotalResources { get; private set; }
    public int ResourcesLoaded => _done.Count;

    public void LoadDispatch(Dispatcher dispatcher)
    {
        var resource = GlobalObjectManager.ObjectManager.Get<IRaylibResource>()!;
        var nonExisting = new List<string>();
        var manager = new SoundFxManager<T>(_poolSize, _name);
        var tasks = new List<Task>();
        
        foreach (var sound in _sound)
            if (resource.Exists(sound.Value))
                tasks.Add(dispatcher.DispatchTaskAsync(() => manager.Load(sound.Key, sound.Value, () => _done.Add(sound.Value)), () => { }));
            else
            {
                tasks.Add(dispatcher.DispatchTaskAsync(() => manager.Load(sound.Key, Path.Combine("Assets", "PlaceHolders", "sound.wav"), () => _done.Add(sound.Value)),
                    () => { }));
                nonExisting.Add($"{sound.Key} -> {sound.Value} does not map to a file.");
            }

        _ = Task.Run(async () =>
        {
            await Task.WhenAll(tasks);

            foreach (var e in Enum.GetValues<T>())
                if (!_sound.ContainsKey(e))
                    nonExisting.Add($"{e} is not mapped!");

            if (nonExisting.Any())
            {
                _logger.LogError("Missing sound files. Using failback " +
                        Path.Combine("Assets", "PlaceHolders", "sound.wav") + ": \n" +
                        string.Join("\n ", nonExisting));
            }

            _sound.Clear();
            GlobalObjectManager.ObjectManager.RegisterList<IMasterVolume>();
            GlobalObjectManager.ObjectManager.Register(manager);
            GlobalObjectManager.ObjectManager.Add<IBackgroundService>(manager);
            GlobalObjectManager.ObjectManager.Add<IMasterVolume>(manager);
            manager.SetMasterVolume(_masterVolume);
            GlobalObjectManager.ObjectManager.Register(new VolumeManager());
        });
    }

    public SoundFxResource<T> AddSound(T sound, string path)
    {
        _sound[sound] = path;
        TotalResources = _sound.Count;
        return this;
    }

    public SoundFxResource<T> SetMasterVolume(float volume)
    {
        _masterVolume = volume;
        return this;
    }

    public SoundFxResource<T> SetName(string name)
    {
        _name = name;
        return this;
    }

    public SoundFxResource<T> UsePlaceHoldersForMissingFiles(string path = "Assets/PlaceHolders/sound.wav")
    {
        foreach (var e in Enum.GetValues<T>())
            if (!_sound.ContainsKey(e))
            {
                _sound.Add(e, path);
                TotalResources = _sound.Count;
            }

        return this;
    }

    public static SoundFxResource<T> Create(int poolSize = 4)
    {
        return new SoundFxResource<T>(poolSize);
    }
}