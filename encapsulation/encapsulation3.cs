using NUnit.Framework.Constraints;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Incapsulation.Weights
{
    public class Indexer
    {
        private readonly double[] arr;
        private readonly int offset;
        private readonly int length;

        public Indexer(double[] parent, int start, int length)
        {
            if (start < 0 || length < 0 || start + length > parent.Length || (start > parent.Length - 1 && length != 0))
                throw new ArgumentException();

            this.offset = start;
            this.length = length;
            this.arr = parent;
        }

        public double this[int index]
        {
            get
            {
                return IsIndexValid(index) ? arr[index + offset] : throw new IndexOutOfRangeException();
            }
            set
            {
                if (!IsIndexValid(index))
                    throw new IndexOutOfRangeException();

                this.arr[index + offset] = value;
            }
        }

        public int Length
        {
            get { return arr.Length - length; }
        }

        private bool IsIndexValid(int index)
        {
            return index >= 0 && index < arr.Length - offset - 1;
        }
    }
}
