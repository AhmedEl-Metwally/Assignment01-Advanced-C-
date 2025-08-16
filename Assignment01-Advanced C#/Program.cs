using Assignment01_Advanced_C_.Models;
using System;
using System.Collections;
using System.Diagnostics.Metrics;
using System.Runtime.Intrinsics.X86;

namespace Assignment01_Advanced_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 1.Create a generic Range<T> class that represents a range of values from a minimum value to a maximum value. 
            //The range should support basic operations such as checking if a value is within the range and determining the length of the range.
            //Requirements:
            //●Create a generic class named Range<T> where T represents the type of values.
            //●Implement a constructor that takes the minimum and maximum values to define the range.
            //●Implement a method IsInRange(T value) that returns true if the given  value is within the range, otherwise false.
            //●Implement a method Length() that returns the length of the range (the difference between the maximum and minimum values).
            //●Note: You can assume that the type T used in the Range<T> class implements the IComparable<T> interface to allow for comparisons.

            processRange<int>("int");
            Console.WriteLine();
            processRange<decimal>("decimal");

            #endregion

            #region 2.You are given an ArrayList containing a sequence of elements. try to reverse the order of elements in the ArrayList in-place(in the same arrayList) without using the built-in Reverse. Implement a function that takes the ArrayList as input and modifies it to have the reversed order of elements.

            ArrayList numbers = new ArrayList();

            Console.WriteLine("Enter numbers to add to the ArrayList:  ");
            int count = int.Parse(Console.ReadLine());

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"Enter ArrayList {i + 1} : ");
                string input = Console.ReadLine();
                numbers.Add(input);
            }

            Console.WriteLine("\nOriginal ArrayList:");
            printArrayList(numbers);

            ReverseArrayList(numbers);

            Console.WriteLine("\nOriginal ArrayList:");
            printArrayList(numbers);

            #endregion

            #region 3.You are given a list of integers. Your task is to find and return a new list containing only the even numbers from the given list.

            List<int> number = new List<int>();

            Console.WriteLine("Enter numbers to add to the list (separated by spaces): ");
            int countNumber = int.Parse(Console.ReadLine());

            for (int i = 0; i < countNumber; i++)
            {
                Console.WriteLine($"Enter number {i + 1} : ");
                int inputNumber = int.Parse(Console.ReadLine());
                numbers.Add(inputNumber);
            }

            Console.WriteLine("\nOriginal List :");
            printNumbers(number);

            List<int> evenNumber = GetEvenNumbers(number);

            Console.WriteLine("\nEven Numbers List :");
            printNumbers(evenNumber);


            #endregion


            #region 4.implement a custom list called FixedSizeList<T> with a predetermined capacity. This list should not allow more elements than its capacity and should provide clear messages if one tries to exceed it or access invalid indices.
            //Requirements:
            //   ●Create a generic class named FixedSizeList<T>.
            //   ●Implement a constructor that takes the fixed capacity of the list as a parameter.
            //   ●Implement an Add method that adds an element to the list, but throws an exception if the list is already full.
            //   ●Implement a Get method that retrieves an element at a specific index in the list but throws an exception for invalid indices.

            Console.WriteLine("Enter the capacity of the list: ");
            int capacity = int.Parse(Console.ReadLine());

            FixedSizeList<int> fixedSizeList = new FixedSizeList<int>(capacity);

            Console.WriteLine($"\nYou can add up to {capacity} elements.");

            for (int i = 0; i < capacity; i++)
            {
                Console.WriteLine($"Enter element {i + 1} to add to the FixedSizeList: ");

                int element = int.Parse(Console.ReadLine());
                fixedSizeList.Add(element);

            }

            fixedSizeList.Display();

            Console.WriteLine("\nEnter an index to retrieve the value: ");
            int index = int.Parse(Console.ReadLine());

            int value = fixedSizeList.GetValue(index);
            Console.WriteLine($"Value at index {index} is: {value}");

            #endregion


            #region 5.Given a string, find the first non-repeated character in it and return its index. If there is no such character, return 
                    // Hint: you can use dictionary

            Console.WriteLine("Enter string : ");
            string inputString = Console.ReadLine();

            int indexs = FindFirstNonRepeatedCharacter(inputString);

            if(indexs != -1)
                Console.WriteLine($"The first non-repeated character is at index: {indexs}");
            else
                Console.WriteLine("There is no non-repeated character in the string.");


            #endregion


        }


        // region 1

        static void processRange<T>(string typeName) where T : IComparable<T>
        {
            Console.WriteLine($"\nProcessing Range<{typeof(T).Name}>");

            Console.Write("Enter Min: ");
            T min = (T)Convert.ChangeType(Console.ReadLine(), typeof(T));

            Console.Write("Enter Max: ");
            T max = (T)Convert.ChangeType(Console.ReadLine(), typeof(T));

            var range = new Range<T>(min, max);
            Console.WriteLine(range);

            Console.Write("Enter a value to check: ");
            T value = (T)Convert.ChangeType(Console.ReadLine(), typeof(T));

            Console.WriteLine($"Length: {range.Length()}");
            Console.WriteLine($"Is {value} in range? {range.IsInRange(value)}");

        }


        //region 2

        static void printArrayList(ArrayList arrayList)
        {
            foreach (var item in arrayList)
                Console.WriteLine(item + " ");
        }

        static void ReverseArrayList(ArrayList arrayList)
        {
            int num = arrayList.Count;
            for (int i = 0; i < num / 2; i++)
            {
                object temp = arrayList[i];
                arrayList[i] = arrayList[num - i - 1];
                arrayList[num - i - 1] = temp;
            }
        }



        //region 3

        static void printNumbers(List<int> 102)
        {
            foreach (var item in ints)
                Console.WriteLine(item + " ");
        }

        static List<int> GetEvenNumbers(List<int> ints)
        {
            List<int> evenNumber = new List<int>();

            foreach (var num in ints)
            {
                if (num % 2 == 0)
                    evenNumber.Add(num);
            }
            return evenNumber;
        }


        // region 5


        static int FindFirstNonRepeatedCharacter(string inputChar)
        {
            Dictionary<char, int> keyValuePairs = new Dictionary<char, int>();

            foreach(char c in inputChar)
            {
                if(keyValuePairs.ContainsKey(c))
                    keyValuePairs[c]++;
                else
                    keyValuePairs[c] = 1;
            }

            for (int i = 0; i < inputChar.Length; i++)
            {
                if (keyValuePairs[inputChar[i]] ==1)
                    return i;
            }
            return -1;

        }



    }
}
