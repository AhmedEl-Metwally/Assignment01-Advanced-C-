using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment01_Advanced_C_.Models
{
    public class FixedSizeList<T>
    {
        #region 4.implement a custom list called FixedSizeList<T> with a predetermined capacity. This list should not allow more elements than its capacity and should provide clear messages if one tries to exceed it or access invalid indices.
        //Requirements:
        //   ●Create a generic class named FixedSizeList<T>.
        //   ●Implement a constructor that takes the fixed capacity of the list as a parameter.
        //   ●Implement an Add method that adds an element to the list, but throws an exception if the list is already full.
        //   ●Implement a Get method that retrieves an element at a specific index in the list but throws an exception for invalid indices.


        private T[] items;
        private int countNum = 0;
        private int capacity;

        public FixedSizeList(int capacity)
        {
            if(capacity <= 0)
            {
                Console.WriteLine("Capacity must be greater than zero.");
                return;
            }

            this.capacity = capacity;
            items = new T[capacity];
        }

        public void Add(T item)
        {
            if(countNum >= capacity)
            {
                Console.WriteLine("List is full. Cannot add more items.");
                return;
            }

            items[countNum] = item;
            countNum++;
        }

        public T GetValue(int index)
        {
          if(index <0 || index >= countNum)
            {
                Console.WriteLine("Index is out of range.");
                return default(T);
            }
            return items[index];
        }

        public void Display()
        {
            Console.WriteLine("Items in the FixedSizeList:");
            for (int i = 0; i < countNum; i++)
                Console.WriteLine(items[i]);
        }



        #endregion


    }
}
