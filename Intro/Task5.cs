using System;

namespace C_Sharp_P58.Intro
{
    internal class Task5
    {
        public void Run()
        {
            Console.WriteLine("Завдання 5");
            string expr = "10+5-3";
            int result = 0;
            int currentNum = 0;
            char sign = '+';

            for (int i = 0; i < expr.Length; i++)
            {
                char c = expr[i];
                if (c >= '0' && c <= '9')
                {
                    currentNum = currentNum * 10 + Convert.ToInt32(c.ToString()) - 48;
                }

                if (c == '+' || c == '-' || i == expr.Length - 1)
                {
                    if (sign == '+') result += currentNum; 
                    else result -= currentNum; 

                    sign = c;
                    currentNum = 0;
                }
            }
            Console.WriteLine($"Результат: {result}");
        }
    }
}