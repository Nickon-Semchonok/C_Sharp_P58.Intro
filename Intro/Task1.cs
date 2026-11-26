using System;

namespace C_Sharp_P58.Intro
{
    internal class Task1
    {
        public void Run()
        {
            Console.WriteLine("Завдання 1");
            int[] A = new int[5];
            int[,] B = new int[3, 4];
            Random rnd = new Random();

            for (int i = 0; i < A.Length; i++)
            {
                A[i] = rnd.Next(1, 10);
            }

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    B[i, j] = rnd.Next(1, 10);
                }
            }

            foreach (int x in A) Console.Write(x + " ");
            Console.WriteLine();

            int min = A[0];
            int max = A[0];
            int totalSum = 0;
            int totalProduct = 1;
            int sumEvenA = 0;

            foreach (int x in A)
            {
                totalSum += x;
                totalProduct *= x;
                if (x < min) min = x;
                if (x > max) max = x;
                if (x % 2 == 0) sumEvenA += x;
            }

            foreach (int x in B)
            {
                totalSum += x;
                totalProduct *= x;
                if (x < min) min = x;
                if (x > max) max = x;
            }

            Console.WriteLine($"Min: {min}, Max: {max}, Сума: {totalSum}, Добуток: {totalProduct}");
        }
    }
}