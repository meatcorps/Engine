using Meatcorps.Engine.Ecs.Components;
using Meatcorps.Engine.Ecs.Data;
using Meatcorps.Engine.Ecs.Services;
using MessagePack;

namespace Meatcorps.Engine.Ecs.Persistence;

public class EcsPersistenceService
{
    private readonly MessagePackSerializerOptions _options;
    private Dictionary<string, ISerializeDeserialize> _handlers = new ();
    internal static EcsComponentType EcsDoNotSerializeType { get; private set; }

    public EcsPersistenceService(IEnumerable<ISerializeDeserialize> handlers, MessagePackSerializerOptions options)
    {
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
        Console.WriteLine("Saving world " + world.Id);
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
        Console.WriteLine("Loading world " + world.Id);
        while (await streamReader.ReadAsync(CancellationToken.None) is { } msgpack)
        {
            var data = MessagePackSerializer.Typeless.Deserialize(msgpack);
            if (data is SerializerStart start)
            {
                _handlers.TryGetValue(start.Type, out handler);
                Console.WriteLine($"Loading {start.Type} handler " + (handler is not null ? "OK" : "FAILED"));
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