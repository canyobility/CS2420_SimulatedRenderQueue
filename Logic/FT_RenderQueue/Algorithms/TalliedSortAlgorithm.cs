using System;
using System.Collections.Generic;
using System.Text;

namespace Logic.FT_RenderQueue.Algorithms
{
    public class TalliedSortAlgorithm : SortAlgorithm
    {
        public int Comparasons { get; private set; }
        public int Swaps { get; private set; }
        public int TotalOperations => Comparasons + Swaps;


        public TalliedSortAlgorithm() : base()
        {
            ResetTally();
        }

        public void ResetTally()
        {
            Comparasons = 0;
            Swaps = 0;
        }

        protected override bool compare(int var1, int var2)
        {
            this.Comparasons++;
            return base.compare(var1, var2);
        }

        protected override void swap(int[] arrayIn, int index0, int index1)
        {
            this.Swaps++;
            base.swap(arrayIn, index0, index1);
        }
    }
}