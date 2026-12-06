using Meatcorps.Engine.Ecs.Data;
using Meatcorps.Engine.Ecs.Services;

namespace Meatcorps.Engine.Ecs.Extensions;

public static class ComponentsSignatureExtensions
{
    public static ComponentsSignature Include<T>(this ComponentsSignature signature)
    {
        var type = EcsComponentRegistry.GetOrRegisterComponentType<T>();
        if (signature.Inclusions.Contains(type))
            return signature;

        var inclusions = signature.Inclusions ?? [];
        Array.Resize(ref inclusions, inclusions.Length + 1);
        inclusions[^1] = type;
        return new ComponentsSignature(inclusions.AsSpan(), signature.Exclusions.AsSpan());
    }
    
    public static ComponentsSignature Exclude<T>(this ComponentsSignature signature)
    {
        var type = EcsComponentRegistry.GetOrRegisterComponentType<T>();
        if (signature.Exclusions.Contains(type))
            return signature;

        var exclusions = signature.Exclusions ?? [];
        Array.Resize(ref exclusions, exclusions.Length + 1);
        exclusions[^1] = type;
        return new ComponentsSignature(signature.Inclusions.AsSpan(), exclusions.AsSpan());
    }
}