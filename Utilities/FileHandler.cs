using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace BakeryManagementSystem
{
    public static class FileHandler
    {
        private static string dataFolder = FindDataFolder();
        private static List<string> warnings = new List<string>();

        private static string FindDataFolder()
        {
            try
            {
                DirectoryInfo dir = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
                while (dir != null)
                {
                    if (dir.GetFiles("*.csproj").Length > 0)
                    {
                        return Path.Combine(dir.FullName, "Data");
                    }
                    dir = dir.Parent;
                }
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
        }

        public static string DataFolder { get { return dataFolder; } }
        public static List<string> Warnings { get { return warnings; } }

        public static string GetPath(string fileName)
        {
            return Path.Combine(dataFolder, fileName);
        }

        public static bool FileExists(string fileName)
        {
            return File.Exists(GetPath(fileName));
        }

        public static List<string> ReadLines(string fileName)
        {
            List<string> lines = new List<string>();
            string path = GetPath(fileName);
            if (!File.Exists(path))
            {
                return lines;
            }
            try
            {
                foreach (string line in File.ReadAllLines(path))
                {
                    if (line.Trim().Length > 0)
                    {
                        lines.Add(line);
                    }
                }
            }
            catch (IOException ex)
            {
                warnings.Add("Warning: could not read " + fileName + ". " + ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                warnings.Add("Warning: no permission to read " + fileName + ". " + ex.Message);
            }
            return lines;
        }

        public static bool WriteLines(string fileName, List<string> lines)
        {
            string path = GetPath(fileName);
            string tempPath = path + ".tmp";
            try
            {
                string folder = Path.GetDirectoryName(path);
                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }
                File.WriteAllLines(tempPath, lines.ToArray());
                if (File.Exists(path))
                {
                    File.Replace(tempPath, path, null);
                }
                else
                {
                    File.Move(tempPath, path);
                }
                return true;
            }
            catch (IOException ex)
            {
                warnings.Add("Warning: could not save " + fileName + ". " + ex.Message);
                return false;
            }
            catch (UnauthorizedAccessException ex)
            {
                warnings.Add("Warning: no permission to save " + fileName + ". " + ex.Message);
                return false;
            }
            finally
            {
                try
                {
                    if (File.Exists(tempPath))
                    {
                        File.Delete(tempPath);
                    }
                }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
        }

        public static string Escape(string text)
        {
            if (text == null)
            {
                text = "";
            }
            if (text.IndexOfAny(new char[] { ',', '"', '\n', '\r' }) >= 0)
            {
                return "\"" + text.Replace("\"", "\"\"") + "\"";
            }
            return text;
        }

        public static string JoinFields(params string[] fields)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < fields.Length; i++)
            {
                if (i > 0)
                {
                    sb.Append(',');
                }
                sb.Append(Escape(fields[i]));
            }
            return sb.ToString();
        }

        public static List<string> SplitLine(string line)
        {
            List<string> fields = new List<string>();
            StringBuilder current = new StringBuilder();
            bool inQuotes = false;
            for (int i = 0; i < line.Length; i++)
            {
                char ch = line[i];
                if (inQuotes)
                {
                    if (ch == '"')
                    {
                        if (i + 1 < line.Length && line[i + 1] == '"')
                        {
                            current.Append('"');
                            i++;
                        }
                        else
                        {
                            inQuotes = false;
                        }
                    }
                    else
                    {
                        current.Append(ch);
                    }
                }
                else
                {
                    if (ch == '"')
                    {
                        inQuotes = true;
                    }
                    else if (ch == ',')
                    {
                        fields.Add(current.ToString());
                        current.Clear();
                    }
                    else
                    {
                        current.Append(ch);
                    }
                }
            }
            fields.Add(current.ToString());
            return fields;
        }

        public static string FormatDecimal(decimal value)
        {
            return value.ToString("0.00", CultureInfo.InvariantCulture);
        }

        public static string FormatDate(DateTime date)
        {
            return date.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        }

        public static bool TryParseDecimal(string text, out decimal value)
        {
            return decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
        }

        public static bool TryParseInt(string text, out int value)
        {
            return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
        }

        public static bool TryParseDate(string text, out DateTime date)
        {
            return DateTime.TryParseExact(text, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
        }

        public static void WarnSkipped(string fileName, int skipped)
        {
            if (skipped > 0)
            {
                warnings.Add("Warning: " + skipped + " invalid line(s) in " + fileName + " were skipped.");
            }
        }
    }
}
