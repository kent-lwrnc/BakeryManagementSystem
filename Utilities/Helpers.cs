using System;
using System.IO;

namespace BakeryManagementSystem
{
    public static class Input
    {
        public static void ClearScreen()
        {
            try
            {
                Console.Write("\u001b[3J");
                Console.Clear();
            }
            catch (IOException)
            {
            }
        }

        public static void Pause()
        {
            Console.Write("Press Enter to continue...");
            Console.ReadLine();
            Console.WriteLine();
        }

        private static void ShowErrorOnPromptLine(string prompt, string error)
        {
            ShowErrorOnPromptLine(prompt, error, 1);
        }

        private static void ShowErrorOnPromptLine(string prompt, string error, int linesUp)
        {
            try
            {
                int top = Console.CursorTop - linesUp;
                if (top < 0)
                {
                    top = 0;
                }
                int width = Console.WindowWidth;
                if (width < 2)
                {
                    width = 80;
                }
                for (int i = 0; i < linesUp; i++)
                {
                    Console.SetCursorPosition(0, top + i);
                    Console.Write(new string(' ', width - 1));
                }
                Console.SetCursorPosition(0, top);
            }
            catch (IOException)
            {
                Console.WriteLine();
            }
            catch (ArgumentOutOfRangeException)
            {
                Console.WriteLine();
            }
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write(error + " ");
            Console.ResetColor();
            Console.Write(prompt);
        }

        private static void StartPrompt(string prompt, string previousError)
        {
            StartPrompt(prompt, previousError, 1);
        }

        private static void StartPrompt(string prompt, string previousError, int linesUp)
        {
            if (previousError != null && previousError.Length > 0)
            {
                ShowErrorOnPromptLine(prompt, previousError, linesUp);
            }
            else
            {
                Console.Write(prompt);
            }
        }

        private static string ReadTrimmedLine()
        {
            string s = Console.ReadLine();
            if (s == null)
            {
                Environment.Exit(0);
            }
            return s.Trim();
        }

        public static string ReadString(string prompt)
        {
            return ReadString(prompt, "");
        }

        public static string ReadString(string prompt, string previousError)
        {
            return ReadString(prompt, previousError, 1);
        }

        public static string ReadString(string prompt, string previousError, int linesUp)
        {
            StartPrompt(prompt, previousError, linesUp);
            while (true)
            {
                string s = ReadTrimmedLine();
                if (s.Length > 0)
                {
                    return s;
                }
                ShowErrorOnPromptLine(prompt, "Cannot be empty.");
            }
        }

        public static int ReadInt(string prompt, int min, int max)
        {
            return ReadInt(prompt, min, max, "");
        }

        public static int ReadInt(string prompt, int min, int max, string previousError)
        {
            StartPrompt(prompt, previousError);
            while (true)
            {
                string s = ReadTrimmedLine();
                int value;
                if (int.TryParse(s, out value) && value >= min && value <= max)
                {
                    return value;
                }
                string error;
                if (max == int.MaxValue)
                {
                    error = "Enter a whole number of " + min + " or more.";
                }
                else
                {
                    error = "Enter a number from " + min + " to " + max + ".";
                }
                ShowErrorOnPromptLine(prompt, error);
            }
        }

        public static decimal ReadDecimal(string prompt, decimal min)
        {
            return ReadDecimal(prompt, min, decimal.MaxValue);
        }

        public static decimal ReadDecimal(string prompt, decimal min, decimal max)
        {
            Console.Write(prompt);
            while (true)
            {
                string s = ReadTrimmedLine();
                decimal value;
                if (decimal.TryParse(s, out value) && value >= min && value <= max)
                {
                    return value;
                }
                string error;
                if (max == decimal.MaxValue)
                {
                    error = "Enter an amount of at least " + min.ToString("N2") + ".";
                }
                else
                {
                    error = "Enter an amount from " + min.ToString("N2") + " to " + max.ToString("N2") + ".";
                }
                ShowErrorOnPromptLine(prompt, error);
            }
        }

        public static bool ReadYesNo(string prompt)
        {
            string full = prompt + " (y/n): ";
            Console.Write(full);
            while (true)
            {
                string s = ReadTrimmedLine().ToLower();
                if (s == "y" || s == "yes")
                {
                    return true;
                }
                if (s == "n" || s == "no")
                {
                    return false;
                }
                ShowErrorOnPromptLine(full, "Type y or n.");
            }
        }

        public static DateTime ReadDate(string prompt, DateTime min, DateTime max)
        {
            Console.Write(prompt);
            while (true)
            {
                string s = ReadTrimmedLine();
                if (s.Length == 0)
                {
                    return DateTime.Today;
                }
                DateTime d;
                if (!DateTime.TryParse(s, out d))
                {
                    ShowErrorOnPromptLine(prompt, "Use the format yyyy-mm-dd.");
                    continue;
                }
                d = d.Date;
                if (d >= min.Date && d <= max.Date)
                {
                    return d;
                }
                ShowErrorOnPromptLine(prompt, "Use a date from " + min.ToString("yyyy-MM-dd") + " to " + max.ToString("yyyy-MM-dd") + ".");
            }
        }

        public static string ReadPassword(string prompt)
        {
            return ReadPassword(prompt, "");
        }

        public static string ReadPassword(string prompt, string previousError)
        {
            StartPrompt(prompt, previousError);
            string password = "";
            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    return password;
                }
                if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0)
                    {
                        password = password.Substring(0, password.Length - 1);
                        Console.Write("\b \b");
                    }
                }
                else if (key.KeyChar >= ' ')
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
            }
        }
    }

    public static class Money
    {
        public static string Format(decimal value)
        {
            return "PHP " + value.ToString("N2");
        }
    }

    public static class Text
    {
        public static string Fit(string s, int width)
        {
            if (s.Length > width)
            {
                return s.Substring(0, width - 1) + ".";
            }
            return s;
        }

        public static string Center(string s, int width)
        {
            if (s.Length >= width)
            {
                return s;
            }
            int left = (width - s.Length) / 2;
            return new string(' ', left) + s;
        }

        public static string Row(string label, string value, int width)
        {
            int pad = width - label.Length - value.Length;
            if (pad < 1)
            {
                pad = 1;
            }
            return label + new string(' ', pad) + value;
        }
    }
}
