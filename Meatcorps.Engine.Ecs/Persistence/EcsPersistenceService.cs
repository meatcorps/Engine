using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.Ecs.Components;
using Meatcorps.Engine.Ecs.Data;
using Meatcorps.Engine.Ecs.Services;
using MessagePack;
using Microsoft.Extensions.Logging;

namespace Meatcorps.Engine.Ecs.Persistence;

public class EcsPersistenceService
{
    private readonly MessagePackSerializerOptions _options;
    private Dictionary<string, ISerializeDeserialize> _handlers = new ();
    private readonly ILogger<EcsPersistenceService> _logger;
    internal static EcsComponentType EcsDoNotSerializeType { get; private set; }

    public EcsPersistenceService(IEnumerable<ISerializeDeserialize> handlers, MessagePackSerializerOptions options)
    {
        _logger = LoggingService.GetLogger<EcsPersistenceService>();
        EcsDoNotSerializeType = EcsComponentRegistry.GetOrRegisterComponentType<EcsDoNotSerialize>();
        _options = options;
        foreach (var handler in handlers)
            AddHandler(handler);
    }

    public EcsPersistenceService(MessagePackSerializerOptions options)
    {
        EcsDoNotSerializeType = EcsComponentRegistry.GetOrRegisterComponentType<EcsDoNotSerialize>();
        _options = options;
    }

    public EcsPersistenceService AddHandler(ISerializeDeserialize handler)
    {
        _handlers.TryAdd(handler.GetType().Name, handler);
        return this;
    }
    
    public void SaveWorld(EcsWorld world, Stream stream)
    {
        _logger.LogInformation("Saving world {Id}", world.Id);
        foreach (var handler in _handlers.Values.OrderBy(x => x.Priority))
        {
            MessagePackSerializer.Typeless.Serialize(stream, new SerializerStart { Type = handler.GetType().Name });
            handler.Serialize(world, stream);
            MessagePackSerializer.Typeless.Serialize(stream, new SerializerStop());
        }
        world.CommandBuffer.Flush(); 
    }

    public async Task LoadWorldAsync(EcsWorld world, Stream stream)
    {
        world.Clear();
        ISerializeDeserialize? handler = null;
        using var streamReader = new MessagePackStreamReader(stream);
        var obj = new object();
        _logger.LogInformation("Loading world {Id}", world.Id);
        while (await streamReader.ReadAsync(CancellationToken.None) is { } msgpack)
        {
            var data = MessagePackSerializer.Typeless.Deserialize(msgpack);
            if (data is SerializerStart start)
            {
                _handlers.TryGetValue(start.Type, out handler);
                _logger.LogInformation("Loading {Type} handler {Handler}", start.Type, handler is not null ? "OK" : "FAILED");
                obj = new object();
                continue;
            }

            if (data is SerializerStop)
                handler = null;

            if (handler is not null && data is not null)
            {
                obj = handler.Deserialize(world, data, obj);
            }
        }
    } 
}