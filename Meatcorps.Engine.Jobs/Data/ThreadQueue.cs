using System.Buffers;
using System.Runtime.CompilerServices;

namespace Meatcorps.Engine.Jobs.Data;

public class ThreadQueue<T> : IDisposable
{
    private int _count;
    private int _position;
    private T[] _buffer;
    private T _empty;
    private volatile bool _disposed;
    private object _lock = new();

    public ThreadQueue(int capacity)
    {
        _buffer = ArrayPool<T>.Shared.Rent(capacity);
        _empty = default;
    }

    public int Enqueue(T item)
    {
        if (_disposed)
            return -1;

        if (_count == _buffer.Length)
        {
            var newBuffer = ArrayPool<T>.Shared.Rent(_buffer.Length * 2);
            Array.Copy(_buffer, 0, newBuffer, 0, _count);
            ArrayPool<T>.Shared.Return(_buffer);
            _buffer = newBuffer;
        }

        _buffer[_count++] = item;
        
        return _count - 1;
    }

    public ref T this[int index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            if (index >= _count)
                return ref _empty;
            return ref _buffer[index];
        }
    }

    public void Reset()
    {
        _position = 0;
        _count = 0;
    }

    public int TotalInQueue => _count;

    public ref T Dequeue(out bool success)
    {
        var slot = Interlocked.Increment(ref _position) - 1;

        if (slot >= _count)
        {
            while (true)
            {
                var current = _position;
                if (current <= _count)
                    break;

                if (Interlocked.CompareExchange(ref _position, _count, current) == current)
                    break;
            }
            success = false;
            return ref _empty;
        }

        success = true;
        return ref _buffer[slot];
    }

    public ReadOnlySpan<T> AllIncludingDone() => _buffer.AsSpan(0, _count);

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;
        ArrayPool<T>.Shared.Return(_buffer);
    }
}