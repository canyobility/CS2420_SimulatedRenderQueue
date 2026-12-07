using System;
using System.Collections.Generic;
using System.Text;

namespace Logic.FT_RenderQueue.Algorithms.Search
{
    public class SelectionSort : TalliedSortAlgorithm
    {
        public SelectionSort() : base("Selection Sort", new DateTime(2026, 9, 6))
        { }

        /// <summary>
        /// Sorts an array of intagers using the SelectionSort algorithm.
        /// </summary>
        /// <param name="arrayIn">Array to sort.</param>
        /// <returns>int[], sorted array.</returns>
        public override int[] Sort(int[] arrayIn)
        {
            for (int i = 0; i < arrayIn.Length; i++)
            {
                int currentItem = i;
                int currentMinimum = GetCurrentMinimumIndex(arrayIn, i);

                if (currentMinimum != currentItem)
                {
                    this.swap(arrayIn, currentMinimum, currentItem);
                }
            }


            return arrayIn;
        }


        // Helper method to get the smallest item in the unsorted partition 
        // of the array. 
        private int GetCurrentMinimumIndex(int[] arrayIn, int i)
        {
            int currentMinimum = i;
            for (int e = i + 1; e < arrayIn.Length; e++)
            {
                if (this.compare(arrayIn[e], arrayIn[currentMinimum]))
                {
                    currentMinimum = e;
                }
            }

            return currentMinimum;
        }
    }
}
