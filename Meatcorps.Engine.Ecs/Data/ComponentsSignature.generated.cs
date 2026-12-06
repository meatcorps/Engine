//GENERATED CODE, DO NOT EDIT use CodeGenerator.cs!

using Meatcorps.Engine.Ecs.Data;
using Meatcorps.Engine.Ecs.Services;

namespace Meatcorps.Engine.Ecs.Data;

public class ComponentsSignature: IEquatable<ComponentsSignature>
{
    private readonly int _hash;
    public readonly EcsComponentType[] Inclusions;
    public readonly EcsComponentType[] Exclusions;
    public readonly LargeBits IncludedBits;
    public readonly LargeBits ExcludedBits;
    
    public ComponentsSignature(ReadOnlySpan<EcsComponentType> inclusions, ReadOnlySpan<EcsComponentType> exclusions)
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
    
    public bool Equals(ComponentsSignature? other)
    {
        if (other is null) 
            return false;
        return _hash == other._hash;
    }
    
    public override bool Equals(object? obj) => Equals(obj as ComponentsSignature);

    public static ComponentsSignature Create1Include<TInclude1>() 
        where TInclude1 : struct 
    {
        var include1 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude1>();
        return new ComponentsSignature(new[] {include1}, Array.Empty<EcsComponentType>()); 
    } 
    
    public static ComponentsSignature Create1Include1Exclude<TInclude1, TExclude1>() 
        where TInclude1 : struct 
        where TExclude1 : struct
    {
        var include1 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude1>();
        var exclude1 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude1>();
        return new ComponentsSignature(new[] {include1}, new[] {exclude1}); 
    } 
    
    public static ComponentsSignature Create1Include2Excludes<TInclude1, TExclude1, TExclude2>() 
        where TInclude1 : struct 
        where TExclude1 : struct 
        where TExclude2 : struct
    {
        var include1 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude1>();
        var exclude1 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude1>();
        var exclude2 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude2>();
        return new ComponentsSignature(new[] {include1}, new[] {exclude1, exclude2}); 
    } 
    
    public static ComponentsSignature Create1Include3Excludes<TInclude1, TExclude1, TExclude2, TExclude3>() 
        where TInclude1 : struct 
        where TExclude1 : struct 
        where TExclude2 : struct 
        where TExclude3 : struct
    {
        var include1 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude1>();
        var exclude1 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude1>();
        var exclude2 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude2>();
        var exclude3 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude3>();
        return new ComponentsSignature(new[] {include1}, new[] {exclude1, exclude2, exclude3}); 
    } 
    //END REPEAT

    public static ComponentsSignature Create2Include<TInclude1,TInclude2>() 
        where TInclude1 : struct 
        where TInclude2 : struct 
    {
        var include1 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude1>();
        var include2 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude2>();
        return new ComponentsSignature(new[] {include1,include2}, Array.Empty<EcsComponentType>()); 
    } 
    
    public static ComponentsSignature Create2Include1Exclude<TInclude1,TInclude2, TExclude1>() 
        where TInclude1 : struct 
        where TInclude2 : struct 
        where TExclude1 : struct
    {
        var include1 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude1>();
        var include2 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude2>();
        var exclude1 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude1>();
        return new ComponentsSignature(new[] {include1,include2}, new[] {exclude1}); 
    } 
    
    public static ComponentsSignature Create2Include2Excludes<TInclude1,TInclude2, TExclude1, TExclude2>() 
        where TInclude1 : struct 
        where TInclude2 : struct 
        where TExclude1 : struct 
        where TExclude2 : struct
    {
        var include1 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude1>();
        var include2 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude2>();
        var exclude1 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude1>();
        var exclude2 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude2>();
        return new ComponentsSignature(new[] {include1,include2}, new[] {exclude1, exclude2}); 
    } 
    
    public static ComponentsSignature Create2Include3Excludes<TInclude1, TInclude2, TExclude1, TExclude2, TExclude3>() 
        where TInclude1 : struct 
        where TInclude2 : struct 
        where TExclude1 : struct 
        where TExclude2 : struct 
        where TExclude3 : struct
    {
        var include1 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude1>();
        var include2 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude2>();
        var exclude1 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude1>();
        var exclude2 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude2>();
        var exclude3 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude3>();
        return new ComponentsSignature(new[] {include1, include2}, new[] {exclude1, exclude2, exclude3}); 
    } 
    //END REPEAT

    public static ComponentsSignature Create3Include<TInclude1,TInclude2,TInclude3>() 
        where TInclude1 : struct 
        where TInclude2 : struct 
        where TInclude3 : struct 
    {
        var include1 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude1>();
        var include2 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude2>();
        var include3 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude3>();
        return new ComponentsSignature(new[] {include1,include2,include3}, Array.Empty<EcsComponentType>()); 
    } 
    
    public static ComponentsSignature Create3Include1Exclude<TInclude1,TInclude2,TInclude3, TExclude1>() 
        where TInclude1 : struct 
        where TInclude2 : struct 
        where TInclude3 : struct 
        where TExclude1 : struct
    {
        var include1 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude1>();
        var include2 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude2>();
        var include3 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude3>();
        var exclude1 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude1>();
        return new ComponentsSignature(new[] {include1,include2,include3}, new[] {exclude1}); 
    } 
    
    public static ComponentsSignature Create3Include2Excludes<TInclude1,TInclude2,TInclude3, TExclude1, TExclude2>() 
        where TInclude1 : struct 
        where TInclude2 : struct 
        where TInclude3 : struct 
        where TExclude1 : struct 
        where TExclude2 : struct
    {
        var include1 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude1>();
        var include2 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude2>();
        var include3 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude3>();
        var exclude1 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude1>();
        var exclude2 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude2>();
        return new ComponentsSignature(new[] {include1,include2,include3}, new[] {exclude1, exclude2}); 
    } 
    
    public static ComponentsSignature Create3Include3Excludes<TInclude1, TInclude2, TInclude3, TExclude1, TExclude2, TExclude3>() 
        where TInclude1 : struct 
        where TInclude2 : struct 
        where TInclude3 : struct 
        where TExclude1 : struct 
        where TExclude2 : struct 
        where TExclude3 : struct
    {
        var include1 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude1>();
        var include2 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude2>();
        var include3 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude3>();
        var exclude1 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude1>();
        var exclude2 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude2>();
        var exclude3 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude3>();
        return new ComponentsSignature(new[] {include1, include2, include3}, new[] {exclude1, exclude2, exclude3}); 
    } 
    //END REPEAT

    public static ComponentsSignature Create4Include<TInclude1,TInclude2,TInclude3,TInclude4>() 
        where TInclude1 : struct 
        where TInclude2 : struct 
        where TInclude3 : struct 
        where TInclude4 : struct 
    {
        var include1 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude1>();
        var include2 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude2>();
        var include3 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude3>();
        var include4 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude4>();
        return new ComponentsSignature(new[] {include1,include2,include3,include4}, Array.Empty<EcsComponentType>()); 
    } 
    
    public static ComponentsSignature Create4Include1Exclude<TInclude1,TInclude2,TInclude3,TInclude4, TExclude1>() 
        where TInclude1 : struct 
        where TInclude2 : struct 
        where TInclude3 : struct 
        where TInclude4 : struct 
        where TExclude1 : struct
    {
        var include1 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude1>();
        var include2 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude2>();
        var include3 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude3>();
        var include4 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude4>();
        var exclude1 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude1>();
        return new ComponentsSignature(new[] {include1,include2,include3,include4}, new[] {exclude1}); 
    } 
    
    public static ComponentsSignature Create4Include2Excludes<TInclude1,TInclude2,TInclude3,TInclude4, TExclude1, TExclude2>() 
        where TInclude1 : struct 
        where TInclude2 : struct 
        where TInclude3 : struct 
        where TInclude4 : struct 
        where TExclude1 : struct 
        where TExclude2 : struct
    {
        var include1 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude1>();
        var include2 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude2>();
        var include3 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude3>();
        var include4 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude4>();
        var exclude1 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude1>();
        var exclude2 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude2>();
        return new ComponentsSignature(new[] {include1,include2,include3,include4}, new[] {exclude1, exclude2}); 
    } 
    
    public static ComponentsSignature Create4Include3Excludes<TInclude1, TInclude2, TInclude3, TInclude4, TExclude1, TExclude2, TExclude3>() 
        where TInclude1 : struct 
        where TInclude2 : struct 
        where TInclude3 : struct 
        where TInclude4 : struct 
        where TExclude1 : struct 
        where TExclude2 : struct 
        where TExclude3 : struct
    {
        var include1 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude1>();
        var include2 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude2>();
        var include3 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude3>();
        var include4 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude4>();
        var exclude1 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude1>();
        var exclude2 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude2>();
        var exclude3 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude3>();
        return new ComponentsSignature(new[] {include1, include2, include3, include4}, new[] {exclude1, exclude2, exclude3}); 
    } 
    //END REPEAT

    public static ComponentsSignature Create5Include<TInclude1,TInclude2,TInclude3,TInclude4,TInclude5>() 
        where TInclude1 : struct 
        where TInclude2 : struct 
        where TInclude3 : struct 
        where TInclude4 : struct 
        where TInclude5 : struct 
    {
        var include1 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude1>();
        var include2 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude2>();
        var include3 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude3>();
        var include4 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude4>();
        var include5 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude5>();
        return new ComponentsSignature(new[] {include1,include2,include3,include4,include5}, Array.Empty<EcsComponentType>()); 
    } 
    
    public static ComponentsSignature Create5Include1Exclude<TInclude1,TInclude2,TInclude3,TInclude4,TInclude5, TExclude1>() 
        where TInclude1 : struct 
        where TInclude2 : struct 
        where TInclude3 : struct 
        where TInclude4 : struct 
        where TInclude5 : struct 
        where TExclude1 : struct
    {
        var include1 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude1>();
        var include2 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude2>();
        var include3 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude3>();
        var include4 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude4>();
        var include5 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude5>();
        var exclude1 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude1>();
        return new ComponentsSignature(new[] {include1,include2,include3,include4,include5}, new[] {exclude1}); 
    } 
    
    public static ComponentsSignature Create5Include2Excludes<TInclude1,TInclude2,TInclude3,TInclude4,TInclude5, TExclude1, TExclude2>() 
        where TInclude1 : struct 
        where TInclude2 : struct 
        where TInclude3 : struct 
        where TInclude4 : struct 
        where TInclude5 : struct 
        where TExclude1 : struct 
        where TExclude2 : struct
    {
        var include1 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude1>();
        var include2 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude2>();
        var include3 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude3>();
        var include4 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude4>();
        var include5 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude5>();
        var exclude1 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude1>();
        var exclude2 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude2>();
        return new ComponentsSignature(new[] {include1,include2,include3,include4,include5}, new[] {exclude1, exclude2}); 
    } 
    
    public static ComponentsSignature Create5Include3Excludes<TInclude1, TInclude2, TInclude3, TInclude4, TInclude5, TExclude1, TExclude2, TExclude3>() 
        where TInclude1 : struct 
        where TInclude2 : struct 
        where TInclude3 : struct 
        where TInclude4 : struct 
        where TInclude5 : struct 
        where TExclude1 : struct 
        where TExclude2 : struct 
        where TExclude3 : struct
    {
        var include1 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude1>();
        var include2 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude2>();
        var include3 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude3>();
        var include4 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude4>();
        var include5 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude5>();
        var exclude1 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude1>();
        var exclude2 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude2>();
        var exclude3 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude3>();
        return new ComponentsSignature(new[] {include1, include2, include3, include4, include5}, new[] {exclude1, exclude2, exclude3}); 
    } 
    //END REPEAT

    public static ComponentsSignature Create6Include<TInclude1,TInclude2,TInclude3,TInclude4,TInclude5,TInclude6>() 
        where TInclude1 : struct 
        where TInclude2 : struct 
        where TInclude3 : struct 
        where TInclude4 : struct 
        where TInclude5 : struct 
        where TInclude6 : struct 
    {
        var include1 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude1>();
        var include2 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude2>();
        var include3 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude3>();
        var include4 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude4>();
        var include5 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude5>();
        var include6 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude6>();
        return new ComponentsSignature(new[] {include1,include2,include3,include4,include5,include6}, Array.Empty<EcsComponentType>()); 
    } 
    
    public static ComponentsSignature Create6Include1Exclude<TInclude1,TInclude2,TInclude3,TInclude4,TInclude5,TInclude6, TExclude1>() 
        where TInclude1 : struct 
        where TInclude2 : struct 
        where TInclude3 : struct 
        where TInclude4 : struct 
        where TInclude5 : struct 
        where TInclude6 : struct 
        where TExclude1 : struct
    {
        var include1 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude1>();
        var include2 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude2>();
        var include3 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude3>();
        var include4 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude4>();
        var include5 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude5>();
        var include6 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude6>();
        var exclude1 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude1>();
        return new ComponentsSignature(new[] {include1,include2,include3,include4,include5,include6}, new[] {exclude1}); 
    } 
    
    public static ComponentsSignature Create6Include2Excludes<TInclude1,TInclude2,TInclude3,TInclude4,TInclude5,TInclude6, TExclude1, TExclude2>() 
        where TInclude1 : struct 
        where TInclude2 : struct 
        where TInclude3 : struct 
        where TInclude4 : struct 
        where TInclude5 : struct 
        where TInclude6 : struct 
        where TExclude1 : struct 
        where TExclude2 : struct
    {
        var include1 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude1>();
        var include2 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude2>();
        var include3 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude3>();
        var include4 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude4>();
        var include5 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude5>();
        var include6 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude6>();
        var exclude1 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude1>();
        var exclude2 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude2>();
        return new ComponentsSignature(new[] {include1,include2,include3,include4,include5,include6}, new[] {exclude1, exclude2}); 
    } 
    
    public static ComponentsSignature Create6Include3Excludes<TInclude1, TInclude2, TInclude3, TInclude4, TInclude5, TInclude6, TExclude1, TExclude2, TExclude3>() 
        where TInclude1 : struct 
        where TInclude2 : struct 
        where TInclude3 : struct 
        where TInclude4 : struct 
        where TInclude5 : struct 
        where TInclude6 : struct 
        where TExclude1 : struct 
        where TExclude2 : struct 
        where TExclude3 : struct
    {
        var include1 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude1>();
        var include2 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude2>();
        var include3 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude3>();
        var include4 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude4>();
        var include5 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude5>();
        var include6 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude6>();
        var exclude1 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude1>();
        var exclude2 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude2>();
        var exclude3 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude3>();
        return new ComponentsSignature(new[] {include1, include2, include3, include4, include5, include6}, new[] {exclude1, exclude2, exclude3}); 
    } 
    //END REPEAT

    public static ComponentsSignature Create7Include<TInclude1,TInclude2,TInclude3,TInclude4,TInclude5,TInclude6,TInclude7>() 
        where TInclude1 : struct 
        where TInclude2 : struct 
        where TInclude3 : struct 
        where TInclude4 : struct 
        where TInclude5 : struct 
        where TInclude6 : struct 
        where TInclude7 : struct 
    {
        var include1 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude1>();
        var include2 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude2>();
        var include3 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude3>();
        var include4 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude4>();
        var include5 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude5>();
        var include6 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude6>();
        var include7 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude7>();
        return new ComponentsSignature(new[] {include1,include2,include3,include4,include5,include6,include7}, Array.Empty<EcsComponentType>()); 
    } 
    
    public static ComponentsSignature Create7Include1Exclude<TInclude1,TInclude2,TInclude3,TInclude4,TInclude5,TInclude6,TInclude7, TExclude1>() 
        where TInclude1 : struct 
        where TInclude2 : struct 
        where TInclude3 : struct 
        where TInclude4 : struct 
        where TInclude5 : struct 
        where TInclude6 : struct 
        where TInclude7 : struct 
        where TExclude1 : struct
    {
        var include1 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude1>();
        var include2 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude2>();
        var include3 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude3>();
        var include4 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude4>();
        var include5 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude5>();
        var include6 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude6>();
        var include7 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude7>();
        var exclude1 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude1>();
        return new ComponentsSignature(new[] {include1,include2,include3,include4,include5,include6,include7}, new[] {exclude1}); 
    } 
    
    public static ComponentsSignature Create7Include2Excludes<TInclude1,TInclude2,TInclude3,TInclude4,TInclude5,TInclude6,TInclude7, TExclude1, TExclude2>() 
        where TInclude1 : struct 
        where TInclude2 : struct 
        where TInclude3 : struct 
        where TInclude4 : struct 
        where TInclude5 : struct 
        where TInclude6 : struct 
        where TInclude7 : struct 
        where TExclude1 : struct 
        where TExclude2 : struct
    {
        var include1 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude1>();
        var include2 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude2>();
        var include3 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude3>();
        var include4 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude4>();
        var include5 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude5>();
        var include6 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude6>();
        var include7 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude7>();
        var exclude1 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude1>();
        var exclude2 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude2>();
        return new ComponentsSignature(new[] {include1,include2,include3,include4,include5,include6,include7}, new[] {exclude1, exclude2}); 
    } 
    
    public static ComponentsSignature Create7Include3Excludes<TInclude1, TInclude2, TInclude3, TInclude4, TInclude5, TInclude6, TInclude7, TExclude1, TExclude2, TExclude3>() 
        where TInclude1 : struct 
        where TInclude2 : struct 
        where TInclude3 : struct 
        where TInclude4 : struct 
        where TInclude5 : struct 
        where TInclude6 : struct 
        where TInclude7 : struct 
        where TExclude1 : struct 
        where TExclude2 : struct 
        where TExclude3 : struct
    {
        var include1 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude1>();
        var include2 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude2>();
        var include3 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude3>();
        var include4 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude4>();
        var include5 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude5>();
        var include6 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude6>();
        var include7 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude7>();
        var exclude1 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude1>();
        var exclude2 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude2>();
        var exclude3 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude3>();
        return new ComponentsSignature(new[] {include1, include2, include3, include4, include5, include6, include7}, new[] {exclude1, exclude2, exclude3}); 
    } 
    //END REPEAT

    public static ComponentsSignature Create8Include<TInclude1,TInclude2,TInclude3,TInclude4,TInclude5,TInclude6,TInclude7,TInclude8>() 
        where TInclude1 : struct 
        where TInclude2 : struct 
        where TInclude3 : struct 
        where TInclude4 : struct 
        where TInclude5 : struct 
        where TInclude6 : struct 
        where TInclude7 : struct 
        where TInclude8 : struct 
    {
        var include1 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude1>();
        var include2 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude2>();
        var include3 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude3>();
        var include4 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude4>();
        var include5 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude5>();
        var include6 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude6>();
        var include7 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude7>();
        var include8 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude8>();
        return new ComponentsSignature(new[] {include1,include2,include3,include4,include5,include6,include7,include8}, Array.Empty<EcsComponentType>()); 
    } 
    
    public static ComponentsSignature Create8Include1Exclude<TInclude1,TInclude2,TInclude3,TInclude4,TInclude5,TInclude6,TInclude7,TInclude8, TExclude1>() 
        where TInclude1 : struct 
        where TInclude2 : struct 
        where TInclude3 : struct 
        where TInclude4 : struct 
        where TInclude5 : struct 
        where TInclude6 : struct 
        where TInclude7 : struct 
        where TInclude8 : struct 
        where TExclude1 : struct
    {
        var include1 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude1>();
        var include2 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude2>();
        var include3 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude3>();
        var include4 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude4>();
        var include5 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude5>();
        var include6 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude6>();
        var include7 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude7>();
        var include8 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude8>();
        var exclude1 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude1>();
        return new ComponentsSignature(new[] {include1,include2,include3,include4,include5,include6,include7,include8}, new[] {exclude1}); 
    } 
    
    public static ComponentsSignature Create8Include2Excludes<TInclude1,TInclude2,TInclude3,TInclude4,TInclude5,TInclude6,TInclude7,TInclude8, TExclude1, TExclude2>() 
        where TInclude1 : struct 
        where TInclude2 : struct 
        where TInclude3 : struct 
        where TInclude4 : struct 
        where TInclude5 : struct 
        where TInclude6 : struct 
        where TInclude7 : struct 
        where TInclude8 : struct 
        where TExclude1 : struct 
        where TExclude2 : struct
    {
        var include1 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude1>();
        var include2 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude2>();
        var include3 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude3>();
        var include4 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude4>();
        var include5 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude5>();
        var include6 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude6>();
        var include7 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude7>();
        var include8 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude8>();
        var exclude1 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude1>();
        var exclude2 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude2>();
        return new ComponentsSignature(new[] {include1,include2,include3,include4,include5,include6,include7,include8}, new[] {exclude1, exclude2}); 
    } 
    
    public static ComponentsSignature Create8Include3Excludes<TInclude1, TInclude2, TInclude3, TInclude4, TInclude5, TInclude6, TInclude7, TInclude8, TExclude1, TExclude2, TExclude3>() 
        where TInclude1 : struct 
        where TInclude2 : struct 
        where TInclude3 : struct 
        where TInclude4 : struct 
        where TInclude5 : struct 
        where TInclude6 : struct 
        where TInclude7 : struct 
        where TInclude8 : struct 
        where TExclude1 : struct 
        where TExclude2 : struct 
        where TExclude3 : struct
    {
        var include1 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude1>();
        var include2 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude2>();
        var include3 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude3>();
        var include4 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude4>();
        var include5 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude5>();
        var include6 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude6>();
        var include7 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude7>();
        var include8 = EcsComponentRegistry.GetOrRegisterComponentType<TInclude8>();
        var exclude1 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude1>();
        var exclude2 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude2>();
        var exclude3 = EcsComponentRegistry.GetOrRegisterComponentType<TExclude3>();
        return new ComponentsSignature(new[] {include1, include2, include3, include4, include5, include6, include7, include8}, new[] {exclude1, exclude2, exclude3}); 
    } 
    //END REPEAT

}
