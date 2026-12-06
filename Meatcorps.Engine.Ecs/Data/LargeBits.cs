using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

namespace Meatcorps.Engine.Ecs.Data;

[InlineArray(8)]
public struct LargeBitsBuffer
{
    private ulong _element;
}

public struct LargeBits
{
    private LargeBitsBuffer _bits; 
    private int _length;

    public int Size => _length;

    public LargeBits()
    {
        
    }
    
    public LargeBits(int intialFlag)
    {
        Set(intialFlag);
    }

    public LargeBits(Span<int> flags)
    {
        foreach (var flag in flags)
            Set(flag);
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Set(int flag)
    {
        var index = flag >> 6;
        _bits[index] |= 1UL << (flag & 63);

        if (index >= _length)
            _length = index + 1;
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Unset(int flag)
    {
        var index = flag >> 6;
        _bits[index] &= ~(1UL << (flag & 63));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Clear()
    {
        var zero = Vector256<ulong>.Zero;
        zero.StoreUnsafe(ref Unsafe.AsRef(in _bits[0]));
        zero.StoreUnsafe(ref Unsafe.AsRef(in _bits[4]));
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Has(int flag)
    {
        var index = flag >> 6;
        if (index >= _length)
            return false;
        
        var bit   = flag & 63;
        return (_bits[index] & (1UL << bit)) != 0;
    }
    
    public readonly bool HasAll(LargeBits other)
    {
        if (!Avx2.IsSupported)
        {
            return ((_bits[0] & other._bits[0]) == other._bits[0]) &&
                   ((_bits[1] & other._bits[1]) == other._bits[1]) &&
                   ((_bits[2] & other._bits[2]) == other._bits[2]) &&
                   ((_bits[3] & other._bits[3]) == other._bits[3]) &&
                   ((_bits[4] & other._bits[4]) == other._bits[4]) &&
                   ((_bits[5] & other._bits[5]) == other._bits[5]) &&
                   ((_bits[6] & other._bits[6]) == other._bits[6])&&
                   ((_bits[7] & other._bits[7]) == other._bits[7]);
        }

        var a0 = Vector256.LoadUnsafe(ref Unsafe.AsRef(in _bits[0]));
        var b0 = Vector256.LoadUnsafe(ref Unsafe.AsRef(in other._bits[0]));
        var a1 = Vector256.LoadUnsafe(ref Unsafe.AsRef(in _bits[4]));
        var b1 = Vector256.LoadUnsafe(ref Unsafe.AsRef(in other._bits[4]));

        return Avx.TestC(a0, b0) && Avx.TestC(a1, b1);
    }

    public readonly bool HasAny(LargeBits other)
    {
        if (!Avx2.IsSupported)
        {
            return ((_bits[0] & other._bits[0]) != 0) ||
                   ((_bits[1] & other._bits[1]) != 0) ||
                   ((_bits[2] & other._bits[2]) != 0) ||
                   ((_bits[3] & other._bits[3]) != 0) ||
                   ((_bits[4] & other._bits[4]) != 0) ||
                   ((_bits[5] & other._bits[5]) != 0) ||
                   ((_bits[6] & other._bits[6]) != 0) ||
                   ((_bits[7] & other._bits[7]) != 0);
        }

        var a0 = Vector256.LoadUnsafe(ref Unsafe.AsRef(in _bits[0]));
        var b0 = Vector256.LoadUnsafe(ref Unsafe.AsRef(in other._bits[0]));
        var a1 = Vector256.LoadUnsafe(ref Unsafe.AsRef(in _bits[4]));
        var b1 = Vector256.LoadUnsafe(ref Unsafe.AsRef(in other._bits[4]));

        return !Avx.TestZ(a0, b0) || !Avx.TestZ(a1, b1);
    }
    
    public void GetAllFlags<TReturn>(ref TReturn action) where TReturn : struct, IGetAllFlagsReturnable
    {
        for (var i = 0; i < _length; i++)
        {
            var mask = _bits[i];
            while (mask != 0)
            {
                var index = (i << 6) + BitOperations.TrailingZeroCount(mask);
                action.NextFlag(index);
                mask &= mask - 1;
            }
        }
    }

    public void GetAllFlags(Action<int> action)
    {
        for (var i = 0; i < _length; i++)
        {
            var mask = _bits[i];
            while (mask != 0)
            {
                var index = (i << 6) + BitOperations.TrailingZeroCount(mask);
                action(index);
                mask &= mask - 1;
            }
        }
    }
}

public interface IGetAllFlagsReturnable
{
    void NextFlag(int index);
}