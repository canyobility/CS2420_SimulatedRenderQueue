using Shouldly;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tests.FT_RenderQueue.CircularBuffer
{
    // Test Subclass to expose protected members for testing.
    class Test_CircularBuffer : CircularBuffer<int>
    {
        public Test_CircularBuffer() : base(5)
        { }

        public int testWrapToIndex(int index) => wrapToIndex(index);
    }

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
        public static void TryWrap()
        {
            Test_CircularBuffer test = new Test_CircularBuffer();
            // Assumes a capacity of 5. 

            int[] expectedValuesPositive = new int[] {1, 2, 3, 4, 0, 1, 2, 3, 4, 0};
            int[] expectedValuesNegative = new int[] {4, 3, 2, 1, 0, 4, 3, 2, 1, 0};

            void TestArray(int[] arr)
            {
                for (int i = 0; i < arr.Length; i++)
                    test.testWrapToIndex(i).ShouldBe(arr[i]);
            }


            TestArray(expectedValuesPositive);
            TestArray(expectedValuesNegative);
        }

        [Fact]
        public static void BufferWriteInPlace()
        {
            CircularBuffer<int> buffer = new CircularBuffer<int>(5);
            int totalWrites = 0;
            buffer.OnWrite += _ => totalWrites++;

            BufferListing<int> write = buffer.Write(10);

            buffer.Head.ShouldBe(10);
            buffer.Count.ShouldBe(1);
            totalWrites.ShouldBe(1);
        }
    }
}
