using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__CV_project
{
    using System.Text.Json;

    public static class FileService
    {
        private static string path = "data.json";

        public static Database Load()
        {
            try
            {
                if (!File.Exists(path))
                {
                    LogService.Write("data.json tapilmadi, bos baza yaradildi");
                    return new Database();
                }

                string json = File.ReadAllText(path);
                Database db = JsonSerializer.Deserialize<Database>(json) ?? new Database();
                LogService.Write("Melumatlar fayldan oxundu");
                return db;
            }
            catch (JsonException)
            {
     
                try
                {
                    File.Copy(path, "data_backup.json", true);
                }
                catch (Exception ex)
                {
                    LogService.Write("Backup xetasi: " + ex.Message);
                }

                LogService.Write("data.json xarabdir");
                Console.WriteLine("Melumat fayli xarabdir, bos baza ile baslanir.");
                return new Database();
            }
            catch (Exception ex)
            {
                LogService.Write("Oxuma xetasi: " + ex.Message);
                Console.WriteLine("Fayl oxunmadi: " + ex.Message);
                return new Database();
            }
        }

        public static void Save(Database db)
        {
            try
            {
                JsonSerializerOptions options = new JsonSerializerOptions();
                options.WriteIndented = true;

                File.WriteAllText(path, JsonSerializer.Serialize(db, options));
                LogService.Write("Melumatlar fayla yazildi");
            }
            catch (Exception ex)
            {
                LogService.Write("Yazma xetasi: " + ex.Message);
                Console.WriteLine("Fayla yazilmadi: " + ex.Message);
            }
        }
    }
}
