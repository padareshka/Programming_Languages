
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exer1
{
    internal class Program
    {
        static void PrintArray(int[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i]);
                if (i < arr.Length - 1)
                    Console.Write(", ");
            }
            Console.WriteLine();
        }

        static void ChangeSign(int[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = -arr[i];
            }
        }

        static double CalculateRoot(int[] arr)
        {
            double sum = 0;

            for (int i = 0; i < arr.Length; i++)
            {
                sum += arr[i] * arr[i];
            }

            return Math.Sqrt(sum);
        }

        static long[] CalculateFactorials(int[] arr)
        {
            long[] result = new long[arr.Length];

            for (int i = 0; i < arr.Length; i++)
            {
                long factorial = 1;

                for (int j = 1; j <= Math.Abs(arr[i]); j++)
                {
                    factorial *= j;
                }

                result[i] = factorial;
            }

            return result;
        }

        static void Main(string[] args)
        {
            Console.Write("Введите количество элементов n: ");
            int n = Convert.ToInt32(Console.ReadLine());

            Console.Write("Введите a: ");
            int a = Convert.ToInt32(Console.ReadLine());

            Console.Write("Введите b: ");
            int b = Convert.ToInt32(Console.ReadLine());

            int[] arr = new int[n];

            Random random = new Random();

            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = random.Next(a, b + 1);
            }

            Console.WriteLine("\nИсходный массив:");
            PrintArray(arr);

            ChangeSign(arr);

            Console.WriteLine("\nМассив после изменения знаков:");
            PrintArray(arr);

            double root = CalculateRoot(arr);

            Console.WriteLine("\nКорень из суммы квадратов элементов: " + root);

            long[] factorials = CalculateFactorials(arr);

            Console.WriteLine("\nМассив факториалов модулей элементов:");

            for (int i = 0; i < factorials.Length; i++)
            {
                Console.Write(factorials[i]);

                if (i < factorials.Length - 1)
                    Console.Write(", ");
            }

            Console.WriteLine();
        }
    }
}
