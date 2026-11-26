using System;

namespace C_Sharp_P58.Intro
{
    internal class Task4
    {
        public void Run()
        {
            Console.WriteLine("Завдання 4");
            int[,] m1 = { { 1, 2 }, { 3, 4 } };
            int num = 2;

            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    int res = m1[i, j];
                    res *= num; 
                    Console.Write(res + " ");
                }
                Console.WriteLine();
            }
        }
    }
}