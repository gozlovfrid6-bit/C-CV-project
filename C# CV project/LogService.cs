using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__CV_project
{
    using System.Text.Json;

    public static class LogService
    {
        private static string path = "log.json";

        public static void Write(string process)
        {
            try
            {
                List<LogEntry> logs = new List<LogEntry>();

                if (File.Exists(path))
                {
                    try
                    {
                        string oldJson = File.ReadAllText(path);
                        logs = JsonSerializer.Deserialize<List<LogEntry>>(oldJson) ?? new List<LogEntry>();
                    }
                    catch (JsonException)
                    {
                        File.Copy(path, "log_backup.json", true);
                    }
                }

                LogEntry entry = new LogEntry();
                entry.Date = DateTime.Now;
                entry.Process = process;
                logs.Add(entry);

                JsonSerializerOptions options = new JsonSerializerOptions();
                options.WriteIndented = true;

                File.WriteAllText(path, JsonSerializer.Serialize(logs, options));
            }
            catch (Exception ex)
            {
                Console.WriteLine("Log yazilmadi: " + ex.Message);
            }
        }
    }
}
