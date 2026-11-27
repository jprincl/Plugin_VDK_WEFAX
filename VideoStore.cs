using SDRSharp.Radio;
using System;

namespace SDRSharp.WEFAX
{
    // The video of one recording, kept whole so the image can be drawn again with another slant or shift. Samples are
    // stored as 16-bit values (VideoScale units per video unit, +/-8 video units), in chunks allocated as the
    // recording grows and kept for the next recording. One thread uses a store.
    public unsafe class VideoStore
    {
        public const int Capacity = 19200000; // samples: 40 min at 8000 S/s
        private const int ChunkShift = 16;
        private const int ChunkLength = 1 << ChunkShift; // samples
        private const int ChunkMask = ChunkLength - 1;
        private const float VideoScale = 4096.0f; // stored units per video unit
        private const float MaxStored = 32767.0f;

        private readonly short[][] _chunks = new short[(Capacity + ChunkLength - 1) / ChunkLength][];
        private int _count;

        // Samples stored since Reset.
        public int Count => _count;

        public void Reset()
        {
            _count = 0;
        }

        // video: float. Appends video[offset .. offset + length - 1]; returns the samples stored, fewer than length
        // when the store is full.
        public int Append(UnsafeBuffer video, int offset, int length)
        {
            var videoPtr = (float*)video + offset;
            var total = Math.Min(length, Capacity - _count);
            var done = 0;
            while (done < total)
            {
                var chunkIndex = _count >> ChunkShift;
                var position = _count & ChunkMask;
                var chunk = _chunks[chunkIndex];
                if (chunk == null)
                {
                    chunk = new short[ChunkLength];
                    _chunks[chunkIndex] = chunk;
                }
                var count = Math.Min(total - done, ChunkLength - position);
                for (var i = 0; i < count; i++)
                {
                    var value = videoPtr[done + i] * VideoScale;
                    if (value > MaxStored)
                    {
                        value = MaxStored;
                    }
                    else if (value < -MaxStored)
                    {
                        value = -MaxStored;
                    }
                    chunk[position + i] = (short)Math.Round(value);
                }
                done += count;
                _count += count;
            }
            return total;
        }

        // destination: float, at least length elements. Copies samples start .. start + length - 1 as video units;
        // positions outside [0, Count) get missing.
        public void Read(int start, int length, UnsafeBuffer destination, float missing)
        {
            var destinationPtr = (float*)destination;
            var scale = 1.0f / VideoScale;
            var i = 0;
            while (i < length)
            {
                var index = start + i;
                if (index < 0 || index >= _count)
                {
                    destinationPtr[i] = missing;
                    i++;
                    continue;
                }
                var chunk = _chunks[index >> ChunkShift];
                var position = index & ChunkMask;
                var count = Math.Min(Math.Min(length - i, ChunkLength - position), _count - index);
                for (var j = 0; j < count; j++)
                {
                    destinationPtr[i + j] = chunk[position + j] * scale;
                }
                i += count;
            }
        }
    }
}
