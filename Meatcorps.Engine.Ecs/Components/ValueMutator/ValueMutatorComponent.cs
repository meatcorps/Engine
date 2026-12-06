namespace Meatcorps.Engine.Ecs.Components.ValueMutator;

public struct ValueMutatorComponent
{
    public float Value;
    public bool Min;
    public long Mask;
    public ValueMutatorType Type;
    
    public ValueMutatorComponent(ValueMutatorType type, float value, bool min, long mask)
    {
        Value = value;
        Min = min;
        Mask = mask;
        Type = type;
    }
    
    public ValueMutatorComponent(ValueMutatorType type, float value, long mask)
    {
        Value = value;
        Min = false;
        Mask = mask;
        Type = type;
    }
}

public struct ValueMutatorOwner
{
}

public enum ValueMutatorType: byte
{
    Flat = 0,
    Multiplicative = 1,
    HardCap = 2,
    Override = 3
}