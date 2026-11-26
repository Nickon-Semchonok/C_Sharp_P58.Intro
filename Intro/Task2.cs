using System;

namespace C_Sharp_P58.Intro
{
    internal class Task2
    {
        public void Run()
        {
            Console.WriteLine("Завдання 2");
            int[,] matrix = new int[5, 5];
            Random rnd = new Random();

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    matrix[i, j] = rnd.Next(-10, 11);
                    Console.Write(matrix[i, j] + "\t");
                }
                Console.WriteLine();
            }

            int min = matrix[0, 0];
            int max = matrix[0, 0];
            int minPos = 0;
            int maxPos = 0;
            int currentPos = 0;

            foreach (int x in matrix)
            {
                if (x < min) { min = x; minPos = currentPos; }
                if (x > max) { max = x; maxPos = currentPos; }
                currentPos++;
            }

            int start = minPos;
            int end = maxPos;
            if (minPos > maxPos)
            {
                start = maxPos;
                end = minPos;
            }

            int sumBetween = 0;
            currentPos = 0;
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    if (currentPos > start && currentPos < end)
                    {
                        sumBetween += matrix[i, j];
                    }
                    currentPos++;
                }
            }
            Console.WriteLine($"Сума між мін і макс: {sumBetween}");
        }
    }
}