using System.Collections;

namespace ADVC_
{
    public class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("===== 1. Range<T> Test =====");
            //Range<int> intRange = new Range<int>(10, 30);
            //Console.WriteLine($"Range: {intRange.Minimum} - {intRange.Maximum}");
            //Console.WriteLine($"Is 20 in range? {intRange.IsInRange(20)}");
            //Console.WriteLine($"Length of range: {intRange.Length()}");
            //Console.WriteLine();

            //Console.WriteLine("===== 2. Reverse ArrayList Test =====");
            //ArrayList list = new ArrayList() { 1, 2, 3, 4, 5 };
            //Console.WriteLine("Original List: " + string.Join(", ", list.ToArray()));
            //Range<int>.ReverseArrayListInPlace(list);
            //Console.WriteLine("Reversed List: " + string.Join(", ", list.ToArray()));
            //Console.WriteLine();

            //Console.WriteLine("===== 3. Find Even Numbers Test =====");
            //List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6 };
            //var evenNumbers = Range<int>.FindEvenNumbers(numbers);
            //Console.WriteLine("Even Numbers: " + string.Join(", ", evenNumbers));
            //Console.WriteLine();

            //Console.WriteLine("===== 4. FixedSizeList<T> Test =====");
            //Range<int>.FixedSizeList<string> fixedList = new Range<int>.FixedSizeList<string>(3);
            //fixedList.Add("Apple");
            //fixedList.Add("Banana");
            //fixedList.Add("Cherry");
            //Console.WriteLine($"Item at index 1: {fixedList.Get(1)}");
            //Console.WriteLine($"Count: {fixedList.Count}");
            //Console.WriteLine();

            Console.WriteLine("===== 5. First Non-Repeated Character Index Test =====");
            string str = "dfoedd";
            int index = Range<int>.FindFirstNonRepeatedCharacterIndex(str);
            Console.WriteLine($"String: {str}");
            Console.WriteLine(index != -1 ? $"First non-repeated character: '{str[index]}' at index {index}"  : "No non-repeated character found.");
        }
    }
}