//#define ARRAYS_1
//#define ARRAYS_2
#define JAGGED_ARAYS
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arrys
{
    internal class Program
    {
        static void Main(string[] args)
        {
#if ARRAYS_1
            Console.WriteLine("Arrays");
            //int[]arr= new int[5];
            Console.Write("  Введите размер массива: ");
            int n = Convert.ToInt32(Console.ReadLine());
            int[] arr = new int[n];
            Console.WriteLine($"  Размер массива:{arr.Length} ");
            Console.WriteLine($"  Количество измерений: {arr.Rank} ");
            Console.WriteLine($"  Размер массива:{arr.GetLength(0)} ");
            Random rand = new Random(0);
            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = rand.Next(100);
            }

            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i] + "\t");

            }
            Console.WriteLine();
            foreach (int i in arr) { Console.Write(i + "\t"); }
            Console.WriteLine();
            Console.WriteLine();

            Console.WriteLine($"Сумма элиментов массива: {arr.Sum()}");
            Console.WriteLine($"Среднее арифметическое: {arr.Average()}");
            Console.WriteLine($"Минимальное значение: {arr.Min()}");
            Console.WriteLine($"Максимальное значение: {arr.Max()}");

#endif
#if ARRAYS_2
            Console.Write("Введите количество строк:");
            int rows = Convert.ToInt32(Console.ReadLine());

            Console.Write("Введите количество  элиментов строки:");
            int cols = Convert.ToInt32(Console.ReadLine());

            int[,] i_arr_2 = new int[rows, cols];
            Random rand = new Random(0);
            Console.WriteLine($"Размер массива: {i_arr_2.Length}");
            for (int i = 0; i < i_arr_2.GetLength(0); i++)
            {
                for (int j = 0; j < i_arr_2.GetLength(1); j++)
                {
                    i_arr_2[i, j] = rand.Next(10);
                }

            }
            for (int i = 0; i < i_arr_2.GetLength(0); i++)
            {
                for (int j = 0; j < i_arr_2.GetLength(1); j++)
                {

                    Console.Write(i_arr_2[i, j] + "\t");
                }
                Console.WriteLine();
            }
            Console.WriteLine($"Сумма элиментов массива: {i_arr_2.Cast<int>().Sum()}");
            Console.WriteLine($"Среднее арифметическое: {i_arr_2.Cast<int>().Average()}");
            Console.WriteLine($"Минимальное значение: {i_arr_2.Cast<int>().Min()}");
            Console.WriteLine($"Максимальное значение: {i_arr_2.Cast<int>().Max()}");

#endif
#if JAGGED_ARAYS


            int[][] arr = new int[][]
            {
                new int[]{3,5,8 },
                new int[]{13, 21},
                new int[]{34,55,89 },
                new int[]{144,233 }
            };
            Console.WriteLine($"Jagged Lenght: {arr.Length}");
            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = 0; j< arr[i].Length; j++)
                {
                    Console.Write(arr[i][j] + "\t");
                }
                Console.WriteLine();
            }

#endif
            ураааа






        }
    }
}
