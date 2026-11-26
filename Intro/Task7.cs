using System;
using System.Text;

namespace C_Sharp_P58.Intro
{
    internal class Task7
    {
        public void Run()
        {
            Console.WriteLine("Завдання 7");
            string text = "to die or not to die";
            string forbidden = "die";
            string replacement = "***";
            int count = 0;

            StringBuilder sb = new StringBuilder();
            int i = 0;
            while (i < text.Length) 
            {
                bool match = false;
                if (i + forbidden.Length <= text.Length)
                {
                    string sub = text[i..(i + forbidden.Length)];
                    if (sub == forbidden) match = true;
                }

                if (match)
                {
                    sb.Append(replacement);
                    i += forbidden.Length;
                    count++;
                }
                else
                {
                    sb.Append(text[i]);
                    i++;
                }
            }
            Console.WriteLine(sb.ToString() + $"\nЗамін: {count}");
        }
    }
}