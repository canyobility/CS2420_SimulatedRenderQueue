using Logic.FT_RenderQueue.Datastructures;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tests.FT_RenderQueue.CircularBuffer
{
    public class TS_Queue
    {
        [Fact]
        public static void QueueInstanciation()
        {
            SimpleQueue<int> queue = new SimpleQueue<int>();
            queue.Count.ShouldBe(0);
        }


        [Fact]
        public static void Enqueue()
        {
            SimpleQueue<int> queue = new SimpleQueue<int>();
            for (int i = 0; i < 15; i++)
                queue.Enqueue(i);            

            queue.Count.ShouldBe(15);
        }


        [Fact]
        public static void DequeueEmpty()
        {
            SimpleQueue<int> queue = new SimpleQueue<int>();

            Should.Throw<InvalidOperationException>(() => {
                queue.Dequeue();
            });
            
        }


        [Fact]
        public static void Peek()
        {
            SimpleQueue<int> queue = new SimpleQueue<int>();
            queue.Enqueue(5);

            queue.Peek().ShouldBe(5);
        }


        [Fact]
        public static void PeekEmpty()
        {
            SimpleQueue<int> queue = new SimpleQueue<int>();

            Should.Throw<InvalidOperationException>(() => {
                int currentElement = queue.Peek();
            });

            queue.TryPeek(out _).ShouldBeFalse();

        }


        [Fact]
        public static void Dequeue()
        {
            SimpleQueue<int> queue = new SimpleQueue<int>();

            for (int i = 0; i < 15; i++)
                queue.Enqueue(i);

            for (int i = 0; i < 15; i++)
                queue.Dequeue().ShouldBe(i);
        }


        [Fact]
        public static void Clear()
        {
            SimpleQueue<int> queue = new SimpleQueue<int>();
            for (int i = 0; i < 15; i++)
                queue.Enqueue(i);

            for (int i = 0; i < 15; i++)
                queue.Dequeue();

            queue.Clear();
            queue.Count.ShouldBe(0);
            //queue.Peek();
        }


        [Fact]
        public static void ClearEmpty()
        {
            SimpleQueue<int> queue = new SimpleQueue<int>();
            queue.Clear();
        }

        [Fact]
        public static void IenumerableInterfaceImplimentation()
        {
            throw new NotImplementedException();
        }



    }
}
