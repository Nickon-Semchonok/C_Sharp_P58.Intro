using System;
using System.Text;

namespace C_Sharp_P58.Intro
{
    internal class Task3
    {
        public void Run()
        {
            Console.WriteLine("Завдання 3");
            string text = "abc";
            int shift = 3;
            StringBuilder sb = new StringBuilder();

            foreach (char c in text)
            {
                sb.Append((char)((c + shift - 'a') % 26 + 'a'));
            }
            Console.WriteLine($"Зашифровано: {sb.ToString()}");
        }
    }
}