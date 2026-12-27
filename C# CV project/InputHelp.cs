using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__CV_project
{
    public static class InputHelper
    {
        public static string ReadText(string message)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();

                if (input == null)
                    Environment.Exit(0);

                if (input.Trim() != "")
                    return input.Trim();

                Console.WriteLine("Bos ola bilmez!");
            }
        }

        public static int ReadInt(string message, int min, int max)
        {
            while (true)
            {
                string input = ReadText(message);

                if (int.TryParse(input, out int number) && number >= min && number <= max)
                    return number;

                Console.WriteLine($"{min} ile {max} arasinda reqem daxil edin!");
            }
        }

        public static double ReadDouble(string message, double min, double max)
        {
            while (true)
            {
                string input = ReadText(message);

                if (double.TryParse(input, out double number) && number >= min && number <= max)
                    return number;

                Console.WriteLine($"{min} ile {max} arasinda reqem daxil edin!");
            }
        }

        public static List<string> ReadList(string message)
        {
            List<string> list = new List<string>();
            Console.WriteLine(message + " (bitirmek ucun 0)");

            while (true)
            {
                string input = ReadText("> ");

                if (input == "0")
                    return list;

                list.Add(input);
            }
        }
    }
}
