using System;

namespace SortingApp
{
    /// <summary>
    /// Provides generic sorting algorithms for arrays.
    /// </summary>
    public static class GenericSorter
    {
        /// <summary>
        /// Sorts an array of comparable items using the Insertion Sort algorithm.
        /// </summary>
        /// <typeparam name="T">The type of elements in the array. Must implement IComparable.</typeparam>
        /// <param name="items">The array to be sorted.</param>
        /// <returns>A sorted array in ascending order.</returns>
        public static T[] Sort<T>(T[] array) where T : IComparable<T>
        {
            for (int i = 1; i < array.Length; i++)
            {
                T key = array[i];
                int j = i - 1;

                while (j >= 0 && array[j].CompareTo(key) > 0)
                {
                    array[j + 1] = array[j];
                    j--;
                }

                array[j + 1] = key;
            }

            return array;
        }
    }
}