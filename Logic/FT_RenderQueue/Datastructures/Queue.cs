using System;
using System.Collections.Generic;
using System.Text;

namespace Logic.FT_RenderQueue.Datastructures
{
    public class Queue<T>
    {
        private List<T> backingList;
        public int Count;
        public bool IsEmpty => (Count == 0);

        public Queue()
        {
            throw new NotImplementedException();
        }

        public void EnQueue => throw new NotImplementedException();
        public void Dequeue => throw new NotImplementedException();
        public void Peek => throw new NotImplementedException();
        public void Clear => throw new NotImplementedException();
        public void Contains => throw new NotImplementedException();

    }
}
