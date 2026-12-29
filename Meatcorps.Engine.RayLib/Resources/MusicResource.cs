using System.Collections.Concurrent;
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

public class MusicResource<T> : IAfterInitialize, IAudioInitNeeded where T : struct, Enum
{
    private readonly Dictionary<T, (string path, float volume)> _music = new();
    private float _masterVolume;

    public MusicResource()
    {
        var config = GlobalObjectManager.ObjectManager.Get<IUniversalConfig>() ?? new BasicConfig();
        _masterVolume = config.GetOrDefault("Audio", "MusicVolume", 1f);
        _logger = LoggingService.GetLogger<MusicResource<T>>();
    }

    private ConcurrentBag<bool> _taskDone = new();
    private readonly ILogger<MusicResource<T>> _logger;


    public void LoadDispatch(Dispatcher dispatcher)
    {
        var resource = GlobalObjectManager.ObjectManager.Get<IRaylibResource>()!;
        var nonExisting = new List<string>();
        var manager = new MusicManager<T>();
        _taskDone.Clear();
        
        var tasks = new List<Task>();
        
        foreach (var (k, v) in _music)
        {
            if (resource.Exists(v.path))
            {
                tasks.Add(dispatcher.DispatchTaskAsync(async () =>
                {
                    await manager.Load(k, v.path);
                    
                }, () => { }));
            }
            else
            {
                nonExisting.Add($"{k} -> {v.path} does not map to a file");
                tasks.Add(dispatcher.DispatchTaskAsync(async () =>
                {
                    await manager.Load(k, Path.Combine("Assets", "PlaceHolders", "music.mp3"));
                }, () => { }));
            }
        }

        _ = Task.Run(async () =>
        {
            await Task.WhenAll(tasks);
            
            foreach (var e in Enum.GetValues<T>())
                if (!_music.ContainsKey(e)) 
                    nonExisting.Add($"{e} is not mapped!");

            if (nonExisting.Any())
                _logger.LogError("Missing music files: Using failback {Combine}\n{Join}", Path.Combine("Assets", "PlaceHolders", "music.mp3"), string.Join("\n ", nonExisting));

            _music.Clear();
            GlobalObjectManager.ObjectManager.RegisterList<IMasterVolume>();
            GlobalObjectManager.ObjectManager.Register(manager);
            GlobalObjectManager.ObjectManager.Add<IBackgroundService>(manager);
            GlobalObjectManager.ObjectManager.Add<IMasterVolume>(manager);
            manager.SetMasterVolume(_masterVolume);

            GlobalObjectManager.ObjectManager.Register(new VolumeManager());
        });
    }

    public MusicResource<T> AddMusic(T k, string path, float volume = 1f)
    {
        _music[k] = (path, volume);
        return this;
    }

    public MusicResource<T> SetMasterVolume(float volume)
    {
        _masterVolume = volume;
        return this;
    }

    public MusicResource<T> UsePlaceHoldersForMissingFiles(string path = "Assets/PlaceHolders/music.mp3")
    {
        foreach (var e in Enum.GetValues<T>())
            if (!_music.ContainsKey(e))
            {
                _music.Add(e, (path, 0f));
            }

        return this;
    }

    public static MusicResource<T> Create()
    {
        return new MusicResource<T>();
    }
}