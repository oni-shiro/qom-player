using System.ComponentModel;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace Qom.RingBuffer;

public class RingBuffer<T> where T : struct
{
    private T[] _buffer; // actual buffer
    private int _capacity;
    private int _mask;

    // head is only updated the producer, read by consumer
    private long _head;

    // tail is only updated by consumer, read by producer
    private long _tail;

    public RingBuffer(int capacity)
    {
        _capacity = (int)BitOperations.RoundUpToPowerOf2((nuint)capacity);
        _mask = _capacity - 1;
        _buffer = new T[_capacity];
    }

    public int Capacity => _capacity;
    public int FreeSpace => Capacity - Size;
    public int Size
    {
        get
        {
            long head = Volatile.Read(ref _head); // use Volatile Read to use Memmory Partition
            long tail = Volatile.Read(ref _tail);

            return (int)(head - tail);
        }
    }

    /// <summary>
    /// Writes to RingBuffer 
    /// </summary>
    /// <param name="sourceBuffer"></param>
    /// <returns>Number of elements written</returns>
    public int Write(ReadOnlySpan<T> sourceBuffer)
    {
        if (sourceBuffer.IsEmpty)
        {
            return 0;
        }

        long head = _head; // write updates, head we don't need to read using Volatile
        long tail = Volatile.Read(ref _tail); // vice-versa, we read the tail, so we don't overrite any unread data

        int canWrite = Math.Min(sourceBuffer.Length, FreeSpace); // How much can we actually write

        if (canWrite == 0)
        {
            return 0;
        }

        int startId = (int)(head & _mask); // wrap
        int firstPart = Math.Min(canWrite, _capacity - startId); // either whole canWrite, or whatever remaining on first run

        // slice from 0 to firstpart, copy to buffer
        // instead of using loop, use spans OneShot Copy to copy contigeous memory
        sourceBuffer[..firstPart].CopyTo(_buffer.AsSpan(startId, firstPart));

        int secondPart = canWrite - firstPart;

        if (secondPart == 0)
        {
            // Log whole run is done   
        }

        // We have completed whole ring, again start from 0 
        sourceBuffer.Slice(firstPart, secondPart).CopyTo(_buffer.AsSpan(0, secondPart));

        // Release barrier: all writes into _buffer become visible before _head advances.
        Volatile.Write(ref _head, head + canWrite);
        return canWrite;
    }
    public int Read(Span<T> destination)
    {
        if (destination.IsEmpty)
            return 0;

        // Acquire producer's latest write position before reading sample slots.
        long head = Volatile.Read(ref _head);
        long tail = _tail;

        int availableToRead = (int)(head - tail);
        int toRead = Math.Min(destination.Length, availableToRead);
        if (toRead == 0)
            return 0;

        int startIdx = (int)(tail & _mask);
        int firstPart = Math.Min(toRead, _capacity - startIdx);

        _buffer.AsSpan(startIdx, firstPart).CopyTo(destination[..firstPart]);

        int secondPart = toRead - firstPart;
        if (secondPart > 0)
        {
            _buffer.AsSpan(0, secondPart).CopyTo(destination.Slice(firstPart, secondPart));
        }

        // Release barrier: consumer is done reading these slots before _tail advances.
        Volatile.Write(ref _tail, tail + toRead);
        return toRead;
    }

    // <summary>
    /// Clears buffered items. Call only when playback/decoding is paused or stopped
    /// (not concurrently while producer/consumer threads are actively mutating indices).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Clear()
    {
        Volatile.Write(ref _tail, Volatile.Read(ref _head));
    }

}
