
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hm10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите количество строк (от 5 до 20):");
            int m = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Введите количество столбцов (от 5 до 20):");
            int n = Convert.ToInt32(Console.ReadLine());

            int[,] array = new int[m, n];

            Random random = new Random();

            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    array[i, j] = random.Next(0, 100);
                }
            }

            Console.WriteLine("\nПолученный массив:");
            PrintArray(array);

            Console.WriteLine("\nВведите число для поиска:");
            int number = Convert.ToInt32(Console.ReadLine());

            int row;
            int column;

            if (HasElementLessThan(array, number, out row, out column))
            {
                Console.WriteLine("Найден элемент меньше заданного числа.");
                Console.WriteLine("Индексы: строка " + row + ", столбец " + column);
                Console.WriteLine("Значение элемента: " + array[row, column]);
            }
            else
            {
                Console.WriteLine("Элементов меньше заданного числа нет.");
            }

            Console.WriteLine("\nПроизведения нечетных элементов:");

            long[] products = GetOddProducts(array);

            for (int i = 0; i < m; i++)
            {
                Console.WriteLine("Строка " + i + ": " + products[i]);
            }
        }

        static void PrintArray(int[,] array)
        {
            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    Console.Write("{0,4}", array[i, j]);
                }

                Console.WriteLine();
            }
        }

        static bool HasElementLessThan(int[,] array, int number, out int row, out int column)
        {
            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    if (array[i, j] < number)
                    {
                        row = i;
                        column = j;
                        return true;
                    }
                }
            }

            row = -1;
            column = -1;
            return false;
        }

        static long[] GetOddProducts(int[,] array)
        {
            int m = array.GetLength(0);
            int n = array.GetLength(1);

            long[] products = new long[m];

            for (int i = 0; i < m; i++)
            {
                products[i] = 1;

                for (int j = 0; j < n; j++)
                {
                    if (array[i, j] % 2 != 0)
                    {
                        products[i] = products[i] * array[i, j];
                    }
                }
            }

            return products;
        }
    }
}