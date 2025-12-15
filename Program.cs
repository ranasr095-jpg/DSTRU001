using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)

        {
            //RASHED RANAS
            string[] arr = new string[5];
            Console.WriteLine("Enter five books");
            Console.WriteLine("Enter books : ");

            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = Console.ReadLine();
            }

            Console.WriteLine();
            Array.Sort(arr);
            Console.WriteLine("Output");
            foreach (string s in arr)
            {
                Console.Write($"{s}, ");
            }
            Console.ReadKey();

        }
    }
}
