using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G02_AdvC_01
{
    public class FixedSizeList<T>
    {
        public List<T> Values { get; set; }
        public int Capacity { get; set; }

        public FixedSizeList(int capacity)
        {
            Capacity = capacity;
            Values = new(Capacity);
        }

        public void Add(T value)
        {
            if (Values.Count < Capacity)
                Values.Add(value);
            else
                Console.WriteLine("list is already full");
        }
        public T Get(int index)
        {
            if (index < 0 || index >= Values.Count)
                 Console.WriteLine("out of range");

            return Values[index];
        }
    }
}
