using Meatcorps.Engine.Ecs.Services;

namespace Meatcorps.Engine.Ecs.Data;

internal class ComponentsSignature_TEMPLATE: IEquatable<ComponentsSignature_TEMPLATE>
{
    private readonly int _hash;
    public readonly EcsComponentType[] Inclusions;
    public readonly EcsComponentType[] Exclusions;
    public readonly LargeBits IncludedBits;
    public readonly LargeBits ExcludedBits;
    
    public ComponentsSignature_TEMPLATE(ReadOnlySpan<EcsComponentType> inclusions, ReadOnlySpan<EcsComponentType> exclusions)
    {
        var hash = new HashCode();
        Inclusions = inclusions.ToArray();
        Array.Sort(Inclusions);
        hash.Add(inclusions.Length);
        var includedBits = new LargeBits();
        foreach (var componentType in Inclusions)
        {
            hash.Add(componentType.Index);
            includedBits.Set(componentType.Index);
        }
        IncludedBits = includedBits;

        Exclusions = exclusions.ToArray();
        Array.Sort(Exclusions);
        hash.Add(exclusions.Length);
        var excludedBits = new LargeBits();
        foreach (var componentType in Exclusions)
        {
            hash.Add(componentType.Index);
            excludedBits.Set(componentType.Index);
        }
        ExcludedBits = excludedBits;

        _hash = hash.ToHashCode();
    }
    
    public override int GetHashCode() => _hash;
    
    public bool Equals(ComponentsSignature_TEMPLATE? other)
    {
        if (other is null) 
            return false;
        return _hash == other._hash;
    }
    
    public override bool Equals(object? obj) => Equals(obj as ComponentsSignature_TEMPLATE);

    //START REPEAT=1-8
    public static ComponentsSignature_TEMPLATE Create1Include<TInclude1>() //CHANGEINLINE: TInclude1<>TInclude_X_<>,
        //REPEAT_BLOCK: 1<>_X_
        where TInclude1 : struct 
        //END_REPEAT_BLOCK
    {
        //REPEAT_BLOCK: 1<>_X_
        var include1 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude1>();
        //END_REPEAT_BLOCK
        return new ComponentsSignature_TEMPLATE(new[] {include1}, Array.Empty<EcsComponentType>()); //CHANGEINLINE: include1<>include_X_<>,
    } 
    
    public static ComponentsSignature_TEMPLATE Create1Include1Exclude<TInclude1, TExclude1>() //CHANGEINLINE: TInclude1<>TInclude_X_<>,
        //REPEAT_BLOCK: 1<>_X_
        where TInclude1 : struct 
        //END_REPEAT_BLOCK
        where TExclude1 : struct
    {
        //REPEAT_BLOCK: 1<>_X_
        var include1 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude1>();
        //END_REPEAT_BLOCK
        var exclude1 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude1>();
        return new ComponentsSignature_TEMPLATE(new[] {include1}, new[] {exclude1}); //CHANGEINLINE: include1<>include_X_<>,
    } 
    
    public static ComponentsSignature_TEMPLATE Create1Include2Excludes<TInclude1, TExclude1, TExclude2>() //CHANGEINLINE: TInclude1<>TInclude_X_<>,
        //REPEAT_BLOCK: 1<>_X_
        where TInclude1 : struct 
        //END_REPEAT_BLOCK
        where TExclude1 : struct 
        where TExclude2 : struct
    {
        //REPEAT_BLOCK: 1<>_X_
        var include1 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude1>();
        //END_REPEAT_BLOCK
        var exclude1 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude1>();
        var exclude2 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude2>();
        return new ComponentsSignature_TEMPLATE(new[] {include1}, new[] {exclude1, exclude2}); //CHANGEINLINE: include1<>include_X_<>,
    } 
    
    public static ComponentsSignature_TEMPLATE Create1Include3Excludes<TInclude1, TExclude1, TExclude2, TExclude3>() //CHANGEINLINE: where TInclude1 : struct <>where TInclude_X_ : struct <>|||TInclude1<>TInclude_X_<>, 
        //REPEAT_BLOCK: 1<>_X_
        where TInclude1 : struct 
        //END_REPEAT_BLOCK
        where TExclude1 : struct 
        where TExclude2 : struct 
        where TExclude3 : struct
    {
        //REPEAT_BLOCK: 1<>_X_
        var include1 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude1>();
        //END_REPEAT_BLOCK
        var exclude1 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude1>();
        var exclude2 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude2>();
        var exclude3 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude3>();
        return new ComponentsSignature_TEMPLATE(new[] {include1}, new[] {exclude1, exclude2, exclude3}); //CHANGEINLINE: include1<>include_X_<>, 
    } 
    //REPLACE: Create1Include<>Create_X_Include
    //END REPEAT
}