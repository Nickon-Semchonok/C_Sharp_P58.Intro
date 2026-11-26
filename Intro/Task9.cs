using System;

namespace C_Sharp_P58.Intro
{
    internal class Task9
    {
        public void Run() 
        {
            Console.WriteLine("Завдання 9");
            int rows = 2;
            int cols = 2;
            int mult = 2;
            int[,] matrix = new int[rows, cols];
            Random rnd = new Random();

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = rnd.Next(1, 5);
                    int val = matrix[i, j];
                    val *= mult; 
                    Console.Write(val + "\t"); 
                }
                Console.WriteLine(); 
            }
        }
    }
}