namespace Meatcorps.Engine.Core.Attributes.Generator;

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class AutoLoadAttribute : Attribute
{
    public int Priority { get; }

    public AutoLoadAttribute() : this(0)
    {
    }

    public AutoLoadAttribute(int priority)
    {
        Priority = priority;
    }
}

[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = true)]
public sealed class RequireThisAttribute : Attribute
{
    public Type Dependency { get; }

    public RequireThisAttribute(Type dependency)
    {
        Dependency = dependency;
    }
}

[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = true)]
public sealed class AutoRegisterAttribute<T> : Attribute where T : class
{
}

public interface IRegistrationService<in T> where T : class
{
    void Register(T instance);
}