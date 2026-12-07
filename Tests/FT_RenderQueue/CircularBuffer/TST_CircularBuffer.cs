using Shouldly;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tests.FT_RenderQueue.CircularBuffer
{
    // Test Subclass to expose protected members for testing.
    class Test_CircularBuffer : CircularBuffer<BufferListing<int>>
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
        public static void IndexWrapping()
        {
            Test_CircularBuffer test = new Test_CircularBuffer();
            test.Capacity.ShouldBe(5);
 
            int[] expectedValuesPositive = new int[] {0, 1, 2, 3, 4, 0, 1, 2, 3};
            int[] expectedValuesNegative = new int[] {0, 4, 3, 2, 1, 0, 4, 3, 2};

            void TestArray(int[] arr, int incrimentor = 1)
            {
                for (int i = 0; Math.Abs(i) < arr.Length; i+= incrimentor)
                    test.testWrapToIndex(i).ShouldBe(arr[Math.Abs(i)], "Tested Index: " + i);
            }

            TestArray(expectedValuesPositive);
            TestArray(expectedValuesNegative, -1);
        }


        [Fact]
        public static void BufferWriteInPlace()
        {
            CircularBuffer<int> buffer = new CircularBuffer<int>(5);
            int totalWrites = 0;
            buffer.OnWrite += _ => totalWrites++;

            BufferListing<int> write0 = buffer.Write(10);
            BufferListing<int> write1 = buffer.Write(20);
            BufferListing<int> write2 = buffer.Write(30);

            buffer.Head.ShouldBe(30);
            buffer.Count.ShouldBe(3);
            totalWrites.ShouldBe(3);
        }



        [Fact]
        public static void IndexerAccessorInterface()
        {
            CircularBuffer<int> buffer = new CircularBuffer<int>(5);
            BufferListing<int> write0 = buffer.Write(10);
            BufferListing<int> write1 = buffer.Write(20);
            BufferListing<int> write2 = buffer.Write(30);

            buffer[0].Value.ShouldBe(30); // Head, 30, newest.
            buffer[-1].Value.ShouldBe(20); // Previous frame, 20
            buffer[-2].Value.ShouldBe(10); // Second to last frame, oldest. 

            buffer.Count.ShouldBe(3);
        }


        [Fact]
        public static void BufferToList()
        {
            CircularBuffer<int> buffer = new CircularBuffer<int>(5);
            for (int i = 0; i <= 7; i++)
                buffer.Write(i * 10);

            // Resulting buffer: [ 60, 70, 30, 40, 50 ] 
            // Head: 70.
            // Tail: 30.

            List<BufferListing<int>> listingsA = new List<BufferListing<int>>
            {
                new BufferListing<int>(70),
                new BufferListing<int>(60),
                new BufferListing<int>(50),
                new BufferListing<int>(40),
                new BufferListing<int>(30),
            };

            List<BufferListing<int>> listingsB = new List<BufferListing<int>>
            {
                new BufferListing<int>(50),
                new BufferListing<int>(60),
                new BufferListing<int>(70),
                new BufferListing<int>(30),
                new BufferListing<int>(40),
            };

            List<BufferListing<int>> BufferA = buffer.ToList();
            List<BufferListing<int>> BufferB = buffer.ToList(raw: true);

            for (int i = 0; i < 5; i++)
                BufferA[i].Value.ShouldBe(listingsA[i].Value);

            for (int i = 0; i < 5; i++)
                BufferB[i].Value.ShouldBe(listingsB[i].Value);
        }


        [Fact]
        public static void GetLatestGetOldest()
        {
            CircularBuffer<int> buffer = new CircularBuffer<int>(5);
            for (int i = 0; i <= 5; i++)
                buffer.Write(i * 10);


            BufferListing<int> oldest = buffer.GetOldest();
            BufferListing<int> latest = buffer.GetLatest();

            oldest.Value.ShouldBe(10);
            latest.Value.ShouldBe(50);
        }


        [Fact]
        public static void ClearBuffer()
        {
            CircularBuffer<int> buffer = new CircularBuffer<int>(6);
            for (int i = 0; i <= 15; i++)
                buffer.Write(i * 10);

            buffer.Clear();

            buffer.Count.ShouldBe(0);
            foreach (var listing in buffer)
            {
                listing.ShouldBeNull();
            }

        }
    }
}
