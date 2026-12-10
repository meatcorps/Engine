namespace Meatcorps.Engine.Core.Attributes.Generator;

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class AutoLoadAttribute : Attribute
{
}

[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = true)]
public sealed class AutoRegisterAttribute<T> : Attribute where T : class
{
}

public interface IRegistrationService<in T> where T : class
{
    void Register(T instance);
}