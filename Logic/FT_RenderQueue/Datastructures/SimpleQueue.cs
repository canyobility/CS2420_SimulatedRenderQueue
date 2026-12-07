using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Logic.FT_RenderQueue.Datastructures
{
    /// <summary>
    /// Implimentation of a simple FIFO queue data structure using the built-in List<T> data 
    /// structure provided by dotnet. 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class SimpleQueue<T>
    {
        #region Constructor & Variables
        private List<T> backingList;


        /// <summary>
        /// The number of items waiting in the queue
        /// </summary>
        public int Count => backingList.Count;
        

        /// <summary>
        /// Whenever the queue has no elements.
        /// </summary>
        public bool IsEmpty => (Count == 0);

        
        /// <summary>
        /// SimpleQueue main constructor.
        /// </summary>
        public SimpleQueue()
        {
            backingList = new List<T>();
        }
        #endregion
        #region FIFO Operations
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
        #endregion
        #region Peek methods
        /// <summary>
        /// Returns the current head of the queue.
        /// </summary>
        /// <exception cref="InvalidOperationException">When the queue is empty.</exception>
        /// <returns></returns>
        public T Peek()
        {
            if (backingList.Count == 0)
                throw new InvalidOperationException("Cannot peek empty queue");

            return backingList[0];
        }



        /// <summary>
        /// Safe way to get the head of the queue when the null status of hte head is uncertain.
        /// </summary>
        /// <param name="value">Found value at head.</param>
        /// <returns>bool: Success.</returns>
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
        #endregion
        #region Utilitiy methods.
        /// <summary>
        /// Removes all contents in the queue.
        /// </summary>
        public void Clear()
        {
            if (Count == 0)
                return;


            while (TryPeek(out _) is not false)
                Dequeue();
        }


        /// <summary>
        /// Checks if an item is in the queue via a linear search. 
        /// 
        /// TODO: Replace linear search with HashSet for O(1) time.
        /// </summary>
        /// <param name="value">Value to check.</param>
        /// <returns>Bool, value found?</returns>
        public bool Contains(T value)
        {
            foreach (T item in backingList)
            {
                if (value.Equals(item))
                    return true;

            }
            
            return false;
        }

        public override string ToString()
        {
            string stringOut = string.Empty;
            stringOut += $"SimpleQueue<{typeof(T)}>" + "{\n";
            stringOut += $"  Count: {Count}" + "\n";

            if (Count >= 0)
                stringOut += $"Head: {Peek()}" + "\n";

            stringOut += "}";

            return stringOut;
        }
        #endregion
    }
}
