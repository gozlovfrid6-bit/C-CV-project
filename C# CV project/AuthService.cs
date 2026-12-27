using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__CV_project
{
    public static class AuthService
    {
        public static User? FindUser(Database db, string username)
        {
            for (int i = 0; i < db.Workers.Count; i++)
            {
                if (db.Workers[i].Username == username)
                    return db.Workers[i];
            }

            for (int i = 0; i < db.Employers.Count; i++)
            {
                if (db.Employers[i].Username == username)
                    return db.Employers[i];
            }

            return null;
        }

        public static User? Login(Database db)
        {
            string username = InputHelper.ReadText("Username: ");
            string password = InputHelper.ReadText("Password: ");

            User? user = FindUser(db, username);

            if (user == null || user.Password != password)
            {
                Console.WriteLine("Username ve ya password sehvdir!");
                LogService.Write("Ugursuz giris: " + username);
                return null;
            }

            LogService.Write("Giris edildi: " + username);
            return user;
        }

        public static void Register(Database db)
        {
            int role = InputHelper.ReadInt("1-Worker, 2-Employer: ", 1, 2);
            string username = InputHelper.ReadText("Username: ");

            if (FindUser(db, username) != null)
            {
                Console.WriteLine("Bu username artiq var!");
                LogService.Write("Qeydiyyat alinmadi, username tutulub: " + username);
                return;
            }

            if (role == 1)
            {
                Worker worker = new Worker();
                FillUser(worker, username, UserRole.Worker, GetNextId(db));
                db.Workers.Add(worker);
            }
            else
            {
                Employer employer = new Employer();
                FillUser(employer, username, UserRole.Employer, GetNextId(db));
                db.Employers.Add(employer);
            }

            FileService.Save(db);
            LogService.Write("Yeni qeydiyyat: " + username);
            Console.WriteLine("Qeydiyyat tamamlandi!");
        }

        private static void FillUser(User user, string username, UserRole role, int id)
        {
            user.Id = id;
            user.Username = username;
            user.Role = role;
            user.Password = InputHelper.ReadText("Password: ");
            user.Name = InputHelper.ReadText("Ad: ");
            user.Surname = InputHelper.ReadText("Soyad: ");
            user.City = InputHelper.ReadText("Seher: ");
            user.Phone = InputHelper.ReadText("Telefon: ");
            user.Age = InputHelper.ReadInt("Yas: ", 16, 100);
        }

        private static int GetNextId(Database db)
        {
            int max = 0;

            for (int i = 0; i < db.Workers.Count; i++)
            {
                if (db.Workers[i].Id > max)
                    max = db.Workers[i].Id;
            }

            for (int i = 0; i < db.Employers.Count; i++)
            {
                if (db.Employers[i].Id > max)
                    max = db.Employers[i].Id;
            }

            return max + 1;
        }
    }
}
