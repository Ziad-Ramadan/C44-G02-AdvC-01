using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G02_AdvC_01
{
    public class Program
    {
        #region q2 part one
        public static void Arrayreverser(ArrayList list)
        {
            int left = 0;
            int right = list.Count - 1;

            while (left < right)
            {
                object temp = list[left];
                list[left] = list[right];
                list[right] = temp;

                left++;
                right--;
            }
        }
        #endregion
        #region q3 part one
        public static List<int> Evennumberslist(List<int> numbers)
        {
            List<int> evens = new List<int>();

            foreach (int num in numbers)
            {
                if (num % 2 == 0)
                    evens.Add(num);
            }

            return evens;

        }
        #endregion
        #region q5 pqrt one 
        public static int Find(string word)
        {
            Dictionary<char, int> noofrepation = new Dictionary<char, int>();
            foreach (var ch in word)
                noofrepation[ch] = noofrepation.GetValueOrDefault(ch) + 1;
            for (int i = 0; i < word.Length; i++)
            {
                if (noofrepation[word[i]] == 1)
                    return i;
            }

            return -1;
        }
        #endregion
        public static void Main(string[] args)
        {
            #region q1
            Range<int> firsttry = new Range<int>(1, 100);
            //Console.WriteLine($"{firsttry.reangechecker(103)}");
            //Console.WriteLine($"{firsttry.reangechecker(66)}");
            //Console.WriteLine($"{firsttry.therangelength()}");
            #endregion
            #region q2
            //ArrayList number = new ArrayList() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            //Arrayreverser(number);
            //foreach (int i in number) { Console.Write(i); }
            #endregion
            #region q3
            //List<int> numbers = new List<int>() { 10, 25, 34, 44, 455, 4586, 897, 17 };
            //List<int> evennums = Evennumberslist(numbers);
            //foreach (int n in evennums)
            //    Console.Write(n + " ,");
            #endregion
            #region q4
            //FixedSizeList<int> fixedlist = new FixedSizeList<int>(3);
            //fixedlist.Add(1);
            //fixedlist.Add(2);
            //fixedlist.Add(3);
            //fixedlist.Add(4);
            //fixedlist.Add(5);
            //Console.WriteLine(fixedlist.Get(0));
            //Console.WriteLine(fixedlist.Get(1)); 
            //Console.WriteLine(fixedlist.Get(2)); 
            #endregion
            #region q5
            //int index = Find("ZZZZZIADDDDDD");
            //Console.WriteLine(index);
            #endregion
        }
    }
}
