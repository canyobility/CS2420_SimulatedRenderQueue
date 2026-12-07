using System;
using System.Collections.Generic;
using System.Text;

namespace Logic.FT_RenderQueue.Algorithms.Search
{
    public class BubbleSort : TalliedSortAlgorithm
    {
        public BubbleSort() : base("Bubble Sort", new DateTime(2026, 9, 6))
        { }


        public override int[] Sort(int[] arrayIn)
        {

            bool swapped = false;
            int unsortedPartitionLen = arrayIn.Length;
            do
            {
                swapped = false;
                for (int i = 1; i < unsortedPartitionLen; i++)
                {
                    if (this.compare(arrayIn[i], arrayIn[i - 1]))
                    {
                        this.swap(arrayIn, i, i - 1);
                        swapped = true;
                    }
                }

                unsortedPartitionLen--;

            } while (swapped == true);

            return arrayIn;
        }
    }
}
