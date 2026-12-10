namespace Meatcorps.Engine.Graph.Data;

public interface INodeValue
{
    event Action ValueChanged;
    string Name { get; }
    bool Many { get; }
    Type GetValueType();
    void SetValue(object value, bool import = false);
    object GetValue();
    void Reset();
    INodeValue Duplicate();
    INodeValue Duplicate(string name, bool many, object value);
    
    bool IsCompatibleWith(INodeValue other);
    AutoSyncHandle AutoSyncWith(INodeValue other);
}

public class NodeValue<T> : INodeValue where T : notnull
{
    private T _value;

    private T _default;
    
    public T Value
    {
        get => _value;
        set
        {
            if (EqualityComparer<T>.Default.Equals(_value, value))
                return;
            _value = value;
            ValueChanged?.Invoke();
            ValueChangedWithValue?.Invoke(value);
        }
    }

    public event Action<T> ValueChangedWithValue;
    public event Action ValueChanged;
    public string Name { get; private set; }
    
    public bool Many { get;  private set; }

    public NodeValue()
    {
        
    }
    
    public NodeValue(string name, bool many, T value)
    {   
        Name = name;
        _default = value;
        _value = value;
        Many = many;
    }
    
    public NodeValue(string name, bool many)
    {   
        Name = name;
        _value = default;
        Many = many;
    }
    
    public Type GetValueType() => typeof(T);
    
    public void SetValue(object value, bool import = false)
    {
        if (value is T typedValue)
        {
            if (!import)
                Value = typedValue;
            else
            {
                _value = typedValue;
                _default = typedValue;
            }
        }
    }

    public void Reset()
    {
        Value = _default;
    }
    
    public INodeValue Duplicate() => new NodeValue<T>(Name, Many, _value);
    
    public object GetValue() => _value;
    
    public bool IsCompatibleWith(INodeValue other) => other.GetValueType() == GetValueType();
    
    public AutoSyncHandle AutoSyncWith(INodeValue other)
    {
        var subscribedAction = (T newValue) =>
        {
            Value = newValue;
        };
        if (other is NodeValue<T> typedOther)
        {
            typedOther._value = _value;
            typedOther.ValueChangedWithValue += subscribedAction;
            return new AutoSyncHandle(() => typedOther.ValueChangedWithValue -= subscribedAction);
        }
        return default;
    }
    
    public override string ToString()
    {
        return _value.ToString();
    }

    public INodeValue Duplicate(string name, bool many, object value)
    {
        var newNode = (NodeValue<T>)Duplicate();
        newNode.Name = name;
        newNode.Many = many;
        newNode.SetValue(value, true);
        return newNode;
    }
}

public struct AutoSyncHandle : IDisposable
{
    public AutoSyncHandle(Action action)
    {
        Action = action;
    }

    public Action Action { get; }

    public void Dispose()
    {
        Action?.Invoke();
    }
}