using System.Text;
using Meatcorps.Engine.Ecs.Data;

namespace Meatcorps.Engine.Ecs.Services;

public static class EcsComponentRegistry
{
    private static Dictionary<Type, EcsComponentType> _components = new(64);
    private static Type?[] _componentTypes = new Type[512];
    
    private static readonly object _lock = new();

    public static EcsComponentType GetOrRegisterComponentType<T>()
    {
        var type = typeof(T);
        
        lock (_lock)
        {
            if (_components.TryGetValue(type, out var existing))
                return existing;
            
            var componentType = new EcsComponentType { Type = type, Index = _components.Count + 1 };
            EnsureCapacity();
            _components.TryAdd(type, componentType);
            _componentTypes[componentType.Index] = type;

            return componentType;
        }
    }

    internal static void TryRegisterComponentType(EcsComponentType serialized)
    {
        var type = serialized.Type;
        lock (_lock)
        {
            if (_components.TryGetValue(type, out var existing))
                return;
            
            var componentType = new EcsComponentType { Type = type, Index = _components.Count + 1 };
            EnsureCapacity();
            _components.TryAdd(type, componentType);
            _componentTypes[componentType.Index] = type;
        }
    }
    
    public static bool Contains<T>() => _components.ContainsKey(typeof(T));

    public static ReadOnlySpan<EcsComponentType> GetComponents()
    {
        return _components.Values.ToArray();
    }
    
    public static Type? GetComponentType(int index)
    {
        return _componentTypes[index];
    }

    public static EcsComponentType GetComponentUnsafe(int index)
    {
        return _components[GetComponentType(index)!];
    }

    public static EcsComponentType GetComponentUnsafe(Type type)
    {
        return _components[type];
    }

    public static EcsComponentType GetComponentUnsafe<T>()
    {
        return _components[typeof(T)];
    }
    
    public static bool TryGetComponent<T>(out EcsComponentType type)
    {
        if (_components.TryGetValue(typeof(T), out var componentType))
        {
            type = componentType;
            return true;
        }
        
        type = default;
        return false;
    }
    
    public static void Clear()
    {
        lock (_lock)
        {
            _components.Clear();
            _componentTypes = new Type[64];
        }
    }

    public static string DebugString()
    {
        var sb = new StringBuilder();
        foreach (var type in _components)
        {
            sb.AppendLine($"Type {type.Value.Index} ({type.Value.Type.Name})");
        }
        
        sb.AppendLine("----------------------------------------");

        sb.AppendLine("Component Types:");
        
        for (var i = 0; i < _componentTypes.Length; i++)
        {
            sb.AppendLine($"{i}: {_componentTypes[i]?.Name ?? "null"}");
        }
        return sb.ToString();
    }
    
    private static void EnsureCapacity()
    {
        if (_components.Count >= _componentTypes.Length)
        {
            Array.Resize(ref _componentTypes, _componentTypes.Length * 2);
        }
    }
}