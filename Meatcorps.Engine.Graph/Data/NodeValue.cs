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
    bool IsCompatibleWith(INodeValue other);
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
    public string Name { get; init; }
    
    public bool Many { get; init; }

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
                _value = typedValue;
        }
    }

    public void Reset()
    {
        Value = _default;
    }
    
    public INodeValue Duplicate() => new NodeValue<T>(Name, Many, _value);
    
    public object GetValue() => _value;
    
    public bool IsCompatibleWith(INodeValue other) => other.GetValueType() == GetValueType();
    
    public override string ToString()
    {
        return _value.ToString();
    }
}