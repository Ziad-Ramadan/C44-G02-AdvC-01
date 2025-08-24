using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace C44_G02_AdvC_01
{
    public class Range<T> where T : IComparable<T>
    {
        public T Min { get; set; }
        public T Max { get; set; }

        public Range(T min, T max)
        {
            if (max?.CompareTo(min) < 0)
            {
                Console.WriteLine("the max has to be greater");
            }
            Min = min;
            Max = max;
        }
        public bool reangechecker(T value) => value.CompareTo(Min) >= 0 && value.CompareTo(Max) <= 0;

        public dynamic therangelength()
        {
            return (dynamic)Max - (dynamic)Min;
        }
    }
}
