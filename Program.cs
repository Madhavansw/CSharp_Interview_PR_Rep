using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Program
    {
        static void Main(string[] args)
        {
            //PrintRectangle();
            //PrintLeftTriangle(0);
            //PrintRightTriangle(5);
            //int?[] numbers = { 12, 5, null, 89, 3, 47 };

            //// call the method
            //var (min, max) = FindMinMax(numbers);
            //Console.WriteLine($"Min:{min}, Max:{max}");
            //PrintCenterTriangle(10);
            //PrintDiamond(10);
            //PrintNumberDesc(10);
            PrintNumberAse(10);

            Console.ReadLine();
        }

        public static void PrintRectangle(int? rows = 5, int? column = null)
        {
            int height = rows ?? 3;     // if rows is null, use 3
            int width = column ?? 5;    // if column is null, use 5

            for (int i = 0; i < height; i++)
            {
                for (int j = 0; j < width; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }

        public static void PrintLeftTriangle(int? row = 5)
        {
            int? height = row ?? 5;
            if (height <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(row), "row value shuld be greater than zero!");
            }

            for (int i = 1; i <= height; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }

        public static void PrintRightTriangle(int? rows = null)
        {
            int height = rows ?? 5;     // null or omitted becomes 5

            if (height <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(rows), "Rows must be greater than zero.");
            }

            for (int i = 1; i <= height; i++)               // outer loop: rows
            {
                for (int j = 1; j <= height - i; j++)       // inner loop 1: spaces
                {
                    Console.Write(" ");
                }

                for (int k = 1; k <= i; k++)                // inner loop 2: stars
                {
                    Console.Write("*");
                }

                Console.WriteLine();                        // next line
            }
        }

        public static void PrintElementFromArr(int?[] arr)
        {
            if (arr == null)
            {
                Console.WriteLine("Array is null.");
                return;
            }

            // Print each array element
            foreach (var item in arr)
            {
                Console.WriteLine(item?.ToString() ?? "null");
            }
        }


        public static (int? Min, int? Max) FindMinMax(int?[] arr)
        {
            if (arr == null)
            {
                throw new ArgumentNullException(nameof(arr));
            }

            int? min = null;
            int? max = null;

            foreach (var item in arr)
            {
                // Skip null values
                if (item == null)
                    continue;

                // Initialize min and max with the first non-null value
                if (min == null || item < min)
                {
                    min = item;
                }

                if (max == null || item > max)
                {
                    max = item;
                }
            }

            return (min, max);
        }




        public static void PrintCenterTriangle(int? row)
        {
            if (row == null || row <= 0)
                return;

            for (int i = 1; i <= row; i++)
            {
                // Left spaces
                for (int j = 1; j <= row - i; j++)
                {
                    Console.Write(" ");
                }

                // Print stars in between
                for (int k = 1; k <= (2 * i) - 1; k++)
                {
                    Console.Write("*");
                }

                // Right spaces
                for (int l = 1; l <= row - i; l++)
                {
                    Console.Write(" ");
                }

                Console.WriteLine();
            }
        }


        public static void PrintDiamond(int? row)
        {
            

            // Upper half of diamond
            for (int i = 1; i <= row; i++)
            {
                // Left spaces
                for (int j = 1; j <= row - i; j++)
                {
                    Console.Write(" ");
                }

                // Stars
                for (int k = 1; k <= (2 * i) - 1; k++)
                {
                    Console.Write("*");
                }

                // Right spaces
                for (int l = 1; l <= row - i; l++)
                {
                    Console.Write(" ");
                }

                Console.WriteLine();
            }

            // Lower half of diamond
            for (int i = row.Value - 1; i >= 1; i--)
            {
                // Left spaces
                for (int j = 1; j <= row - i; j++)
                {
                    Console.Write(" ");
                }

                // Stars
                for (int k = 1; k <= (2 * i) - 1; k++)
                {
                    Console.Write("*");
                }

                // Right spaces
                for (int l = 1; l <= row - i; l++)
                {
                    Console.Write(" ");
                }

                Console.WriteLine();
            }
        }
        public static void PrintNumberDesc(int? number)
        {
            for(int? i = number; i >= 0; i--)
            { 
                Console.Write(" ");
                Console.Write(i);
            }
            Console.WriteLine();
        }


        public static void PrintNumberAse(int? number)
        {
            for(int? i = 0; i <= number; i++)
            {
                Console.Write(i);
                Console.Write(" ");
            }
            Console.WriteLine();
        }

   




    }
}
