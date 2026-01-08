using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STEPIK_TASK1
{
    internal class Program
    {
        static void Main(string[] args)
        {
                
                int n = int.Parse(Console.ReadLine()); 
                string[] input = Console.ReadLine().Split(' ');
                int[] array = new int[n];

                for (int i = 0; i < n; i++)
                {
                    array[i] = int.Parse(input[i]);
                }
                Console.WriteLine(string.Join(" ", array));
 
            }
        }
    }
