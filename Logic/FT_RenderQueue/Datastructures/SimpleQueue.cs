using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Logic.FT_RenderQueue.Datastructures
{
    public class SimpleQueue<T> : IEnumerable<T>
    {
        private List<T> backingList;
        public int Count;
        public bool IsEmpty => (Count == 0);

        public SimpleQueue()
        {
            throw new NotImplementedException();
        }

        public void Enqueue() => throw new NotImplementedException();
        public void Dequeue() => throw new NotImplementedException();
        public void Peek() => throw new NotImplementedException();
        public void Clear() => throw new NotImplementedException();
        public void Contains() => throw new NotImplementedException();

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
