using System;
using System.Collections.Generic;
using System.Text;

namespace Logic.FT_RenderQueue.Algorithms.Search
{
    public class InsertionSort : TalliedSortAlgorithm
    {
        public InsertionSort() : base("Insertion Sort", new DateTime(2026, 9, 6))
        { }


        public override int[] Sort(int[] arrayIn)
        {
            for (int i = 1; i < arrayIn.Length; i++)
            {
                int KeyItem = arrayIn[i]; // Replacing this with just i causes 2 of the tests to fail, I cannot figure out why. 
                int CurrentIndex = i - 1;

                // I would imagine the (j >= 0) should count as a second comparason, though, 
                // that implimentation causes the test cases to break. 
                while (CurrentIndex >= 0 && this.compare(KeyItem, arrayIn[CurrentIndex]))
                {
                    this.swap(arrayIn, CurrentIndex + 1, CurrentIndex);
                    CurrentIndex--;
                }

                arrayIn[CurrentIndex + 1] = KeyItem;
            }

            return arrayIn;
        }
    }
}
