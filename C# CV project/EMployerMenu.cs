using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__CV_project
{
    public static class EmployerMenu
    {
        public static void Show(Database db, Employer employer)
        {
            while (true)
            {
                Console.WriteLine("\n1-Vakansiya yarat  2-Vakansiyalarim  3-Vakansiya sil  0-Geri");
                int choice = InputHelper.ReadInt("Secim: ", 0, 6);

                if (choice == 0)
                    return;

                switch (choice)
                {
                    case 1:
                        CreateVacancy(db, employer);
                        break;
                    case 2:
                        ShowVacancies(employer);
                        break;
                    case 3:
                        DeleteVacancy(db, employer);
                        break;
                    case 4:
                        ApplicationService.Review(db, employer);
                        break;
                    case 5:
                        NotificationService.Show(db, employer);
                        break;
                    case 6:
                        FilterService.SearchCVs(db, employer);
                        break;
                }
            }
        }

        private static void CreateVacancy(Database db, Employer employer)
        {
            Vacancy vacancy = new Vacancy();

            // Id butun vakansiyalar arasinda tekrarsiz olmalidir
            int max = 0;
            for (int i = 0; i < db.Employers.Count; i++)
            {
                for (int j = 0; j < db.Employers[i].Vacancies.Count; j++)
                {
                    if (db.Employers[i].Vacancies[j].Id > max)
                        max = db.Employers[i].Vacancies[j].Id;
                }
            }
            vacancy.Id = max + 1;

            vacancy.Title = InputHelper.ReadText("Vakansiyanin adi: ");
            vacancy.City = InputHelper.ReadText("Seher: ");
            vacancy.Salary = InputHelper.ReadDouble("Maas: ", 0, 100000);
            vacancy.RequiredSkills = InputHelper.ReadList("Teleb olunan bacariqlar");

            employer.Vacancies.Add(vacancy);
            FileService.Save(db);
            LogService.Write(employer.Username + " vakansiya yaratdi, id: " + vacancy.Id);
            Console.WriteLine("Vakansiya yaradildi!");
        }

        private static void ShowVacancies(Employer employer)
        {
            LogService.Write(employer.Username + " vakansiyalarina baxdi");

            if (employer.Vacancies.Count == 0)
            {
                Console.WriteLine("Vakansiya yoxdur.");
                return;
            }

            for (int i = 0; i < employer.Vacancies.Count; i++)
            {
                Vacancy vacancy = employer.Vacancies[i];

                Console.WriteLine($"\n--- Vakansiya {vacancy.Id} ---");
                Console.WriteLine("Ad: " + vacancy.Title);
                Console.WriteLine("Seher: " + vacancy.City);
                Console.WriteLine("Maas: " + vacancy.Salary);

                Console.WriteLine("Bacariqlar:");
                for (int j = 0; j < vacancy.RequiredSkills.Count; j++)
                    Console.WriteLine("  " + vacancy.RequiredSkills[j]);
            }
        }

        private static void DeleteVacancy(Database db, Employer employer)
        {
            int id = InputHelper.ReadInt("Silinecek vakansiya id: ", 1, int.MaxValue);

            for (int i = 0; i < employer.Vacancies.Count; i++)
            {
                if (employer.Vacancies[i].Id == id)
                {
                    employer.Vacancies.RemoveAt(i);
                    FileService.Save(db);
                    LogService.Write(employer.Username + " vakansiya sildi, id: " + id);
                    Console.WriteLine("Vakansiya silindi.");
                    return;
                }
            }

            Console.WriteLine("Bu id ile vakansiya tapilmadi.");
        }
    }
}
