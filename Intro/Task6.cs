using System;
using System.Text;

namespace C_Sharp_P58.Intro
{
    internal class Task6
    {
        public void Run()
        {
            Console.WriteLine("Завдання 6");
            string text = "today is a good day. i will walk.";
            StringBuilder sb = new StringBuilder(text);
            bool upper = true;

            for (int i = 0; i < sb.Length; i++)
            {
                char c = sb[i];
                if (upper && c >= 'a' && c <= 'z')
                {
                    sb[i] = (char)(c - 32);
                    upper = false;
                }
                if (c == '.') upper = true;
            }
            Console.WriteLine(sb.ToString());
        }
    }
}