using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Logic.FT_RenderQueue.Datastructures
{
    public class SimpleQueue<T> : IEnumerable<T>
    {
        private List<T> backingList;
        public int Count => backingList.Count;
        public bool IsEmpty => (Count == 0);

        public SimpleQueue()
        {
            backingList = new List<T>();
        }

        /// <summary>
        /// Pushes a new value to the back of the queue.
        /// </summary>
        /// <param name="value">Value to push.</param>
        public void Enqueue(T value)
        {
            backingList.Add(value);
        }


        /// <summary>
        /// Removes & returns the current head from the queue.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public T Dequeue()
        {
            bool success = this.TryPeek(out T head);

            if (success == false)
                throw new InvalidOperationException("Cannot dequeue empty queue. ");

            backingList.RemoveAt(0);
            return head;
        }


        public T Peek() => backingList[0];

        public bool TryPeek(out T value)
        {
            if (Count == 0)
            {
                value = default(T);
                return false;
            }

            value = backingList[0];
            return true;

        }
        public void Clear() => throw new NotImplementedException();
        public bool Contains() => throw new NotImplementedException();

        public override string ToString() => throw new NotImplementedException();
        
        public IEnumerator<T> GetEnumerator()
        {
            throw new NotImplementedException();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
