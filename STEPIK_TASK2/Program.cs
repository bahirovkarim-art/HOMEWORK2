using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STEPIK_TASK2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int numbersArray =int.Parse(Console.ReadLine());
            int[] arr =new int[numbersArray];
            int count = 0;
            for (int i = 0; i <= numbersArray-1;i++)
            {
            arr[i] = int.Parse(Console.ReadLine()); 

            }
            for (int i = 0; i <= numbersArray; i+=2)
            {
                Console.WriteLine(arr[i]);  
            }

        }
    }
}
