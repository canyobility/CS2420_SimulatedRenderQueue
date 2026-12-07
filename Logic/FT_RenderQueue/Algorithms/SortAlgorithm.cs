using System;
using System.Collections.Generic;
using System.Text;

namespace CS_2420_WorkingWIthSorts.Algorithms
{
    public abstract class SortAlgorithm
    {
        public virtual int[] Sort(int[] arrayIn) => throw new NotImplementedException();
        public virtual int Compare(int var1, int var2)
        {
            int largest = this.compare(var1, var2) ? var2 : var1;
            return (largest == var1) ? 1 : 0;
        }

        // Not happy with this design as it means I need to reference the arrayIn everywhere that needs a swap. 
        // But I also dont want to explicitly redesign this class to store an arrayIn. 
        protected virtual void swap(int[] arrayIn, int index0, int index1)
        {
            (arrayIn[index0], arrayIn[index1]) = (arrayIn[index1], arrayIn[index0]);
        }

        protected virtual bool compare(int var1, int var2) => (var1 < var2);
    }
}