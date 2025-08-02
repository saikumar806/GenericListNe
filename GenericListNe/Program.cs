using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericListNe
{
    /*
     * GenericList: is a collection will be representing collection of elements ,
     * every element in the collection will be of same type.
     * With some index value we can access any element in the collection.
     * List is a collection which is implemented using array.
     * List is a dynamic array, which means it can grow and shrink as needed.
     * List is a generic collection, which means it can hold any type of data.
     * List is a zero based index collection, which means the first element is at index 0.
     */
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int>();
            numbers.Add(10);
            numbers.Add(20);
            numbers.Add(30);

            // Display the elements in the list
            Console.WriteLine("Elements in the list:");
            foreach (var number in numbers)
            {
                Console.WriteLine(number);
            }
            // Accessing an element by index

            Console.WriteLine("Element at index 1: " + numbers[1]);
            // Removing an element from the list
            numbers.Remove(20);
            Console.WriteLine("Elements in the list after removing 20:");
            foreach (var number in numbers)
            {
                Console.WriteLine(number);
            }
            // Checking if an element exists in the list
            if (numbers.Contains(30))
            {
                Console.WriteLine("30 is in the list.");
            }
            else
            {
                Console.WriteLine("30 is not in the list.");
            }
            // Getting the count of elements in the list
            Console.WriteLine("Count of elements in the list: " + numbers.Count);
            int[] arr = new int[2];
            numbers.CopyTo(arr, 0);
            Console.WriteLine("Elements copied to array:");

            foreach (var item in arr)
            {
                Console.WriteLine(item);
            }
            // Clearing the list
            numbers.Clear();
            Console.WriteLine("Count of elements in the list after clearing: " + numbers.Count);

        }
    }
}
