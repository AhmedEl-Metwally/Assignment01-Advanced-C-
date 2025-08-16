using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment01_Advanced_C_.Models
{
    public class Range<T> where T : IComparable<T>
    {
  
        #region 1.Create a generic Range<T> class that represents a range of values from a minimum value to a maximum value. 
        //The range should support basic operations such as checking if a value is within the range and determining the length of the range.
        //Requirements:
        //●Create a generic class named Range<T> where T represents the type of values.
        //●Implement a constructor that takes the minimum and maximum values to define the range.
        //●Implement a method IsInRange(T value) that returns true if the given  value is within the range, otherwise false.
        //●Implement a method Length() that returns the length of the range (the difference between the maximum and minimum values).
        //●Note: You can assume that the type T used in the Range<T> class implements the IComparable<T> interface to allow for comparisons.


        public T Min { get;  }
        public T Max { get;  }

        public Range(T min, T max)
        {
            if(min.CompareTo(max)>0)
                throw new ArgumentException("Minimum value cannot be greater than maximum value.");

            Min = min;
            Max = max;
        }

        public bool IsInRange(T value) => value.CompareTo(Min) >= 0 && value.CompareTo(Max) <= 0;

        public decimal Length() => (Convert.ToDecimal(Max)) - (Convert.ToDecimal(Min));
         
        public override string ToString() => $"Range: [{Min}, {Max}]";
        

        #endregion



    }
}
