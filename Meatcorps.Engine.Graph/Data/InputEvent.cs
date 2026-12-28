namespace Meatcorps.Engine.Graph.Data;

public readonly struct InputEvent: IEquatable<InputEvent>
{
    public bool Equals(InputEvent other) => false;

    public override bool Equals(object? obj) => false;

    public override int GetHashCode() => 0;
    
    public static InputEvent Empty => new InputEvent();
}