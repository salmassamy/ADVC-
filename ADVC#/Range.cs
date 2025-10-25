using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADVC_
{
    using System;
    using System.Collections;

    public class Range<T> where T : IComparable<T>
    {
       
        public T Minimum { get; }
        public T Maximum { get; }

        // Constructor
        public Range(T minimum, T maximum)
        {
            // يضمن أن Minimum هو القيمة الأصغر
            if (minimum.CompareTo(maximum) > 0)
            {
                Minimum = maximum;
                Maximum = minimum;
            }
            else
            {
                Minimum = minimum;
                Maximum = maximum;
            }
        }
        #region 2
        public bool IsInRange(T value)
        {
            return value.CompareTo(Minimum) >= 0 && value.CompareTo(Maximum) <= 0;
        }

        public object Length()
        {
            dynamic max = Maximum;
            dynamic min = Minimum;
            return max - min;
        }

        public static void ReverseArrayListInPlace(ArrayList list)
        {
            int start = 0;
            int end = list.Count - 1;

            while (start < end)
            {
                object temp  = list[start];
                list[start] = list[end];
                list[end] = temp;

                 start++;
                end--;
            }
        }
        #endregion
        #region 3
        public static List<int> FindEvenNumbers(List<int> numbers)
        {
            List<int> evenNumbers = new List<int>();

            foreach (int number in numbers)
            {
                if (number % 2 == 0)
                {
                    evenNumbers.Add(number);
                }
            }

            return evenNumbers;
        }
        #endregion
        #region 4

     public class FixedSizeList<T>
      {
        private T[] _items;
        private int _count;
        private readonly int _capacity;

        public FixedSizeList(int capacity)
        {
            if (capacity < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity cannot be negative.");
            }
            _capacity = capacity;
            _items = new T[capacity];
            _count = 0;
        }

        public void Add(T item)
        {
            if (_count >= _capacity)
            {
                throw new InvalidOperationException($"Cannot add element. The list is full (Capacity: {_capacity}).");
            }

            _items[_count] = item;
            _count++;
        }

        public T Get(int index)
        {
            
            if (index < 0 || index >= _count)
            {
                
                throw new ArgumentOutOfRangeException(nameof(index),
                    $"Invalid index {index}. Index must be between 0 and {_count - 1}.");
            }

            return _items[index];
        }

        public int Count => _count;
    }
        #endregion
        #region 5
       

public static int FindFirstNonRepeatedCharacterIndex(string s)
    {
        if (string.IsNullOrEmpty(s))
        {
            return -1;
        }

        Dictionary<char, int> charCounts = new Dictionary<char, int>();

        foreach (char c in s)
        {
            if (charCounts.ContainsKey(c))
            {
                charCounts[c]++;
            }
            else
            {
                charCounts.Add(c, 1);
            }
        }
       for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];
            if (charCounts[c] == 1)
            {
                return i; 
            }
        }

        return -1;
    }
    #endregion

}
}
