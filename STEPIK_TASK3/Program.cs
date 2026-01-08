using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STEPIK_TASK3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());

            int[] array = new int[n];

            for (int i = 0; i < n; i++)
            {
            int INPUT=int.Parse(Console.ReadLine());
                array[i] = INPUT;
            }
            Console.WriteLine(string.Join(" ", array));
        }
    }
}
