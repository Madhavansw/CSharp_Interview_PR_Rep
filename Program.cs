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
            PrintRectangle();
            PrintLeftTriangle(0);
            PrintRightTriangle(5);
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
            if(height <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(row), "row value shuld be greater than zero!");
            }

           for(int i = 1; i <= height; i++)
            {
                for(int j = 1; j <= i; j++)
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


    }
}
