using Shouldly;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tests.FT_RenderQueue.CircularBuffer
{
    public static class TST_CircularBuffer
    {
        [Fact]
        public static void CircularBufferInstanciation()
        {
            CircularBuffer<int> buffer = new CircularBuffer<int>(5);
            
            buffer.Capacity.ShouldBe(5);
            buffer.Count.ShouldBe(0);
        }


        [Fact]
        public static void CircularBufferResize()
        {
            CircularBuffer<int> buffer = new CircularBuffer<int>(5);
            buffer.Capacity.ShouldBe(5);

            buffer.Resize(10);
            buffer.Capacity.ShouldBe(10);
        }


        [Fact]
        public static void BufferWriteInPlace()
        {
            int totalWrites = 0;
            CircularBuffer<int> buffer = new CircularBuffer<int>(5);
            BufferListing<int> write = buffer.Write(1);

            buffer.OnWrite += _ => totalWrites++;  
            
            totalWrites.ShouldBe(1);
        }
    }
}
