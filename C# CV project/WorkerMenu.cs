using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__CV_project
{
    public static class WorkerMenu
    {
        public static void Show(Database db, Worker worker)
        {
            while (true)
            {
                Console.WriteLine("\n1-CV yarat  2-CV-lerim  3-CV sil  0-Geri");
                int choice = InputHelper.ReadInt("Secim: ", 0, 6);

                if (choice == 0)
                    return;

                switch (choice)
                {
                    case 1:
                        CreateCV(db, worker);
                        break;
                    case 2:
                        ShowCVs(worker);
                        break;
                    case 3:
                        DeleteCV(db, worker);
                        break;
                   case 4:
                        ApplicationService.Apply(db, worker);
                        break;
                    case 5:
                        NotificationService.Show(db, worker);
                        break;
                    case 6:
                        FilterService.SearchVacancies(db, worker);
                        break;
                }
            }
        }

        private static void CreateCV(Database db, Worker worker)
        {
            CV cv = new CV();

            int max = 0;
            for (int i = 0; i < worker.CVs.Count; i++)
            {
                if (worker.CVs[i].Id > max)
                    max = worker.CVs[i].Id;
            }
            cv.Id = max + 1;

            cv.Specialty = InputHelper.ReadText("Ixtisas: ");
            cv.School = InputHelper.ReadText("Oxudugu mekteb: ");
            cv.UniversityScore = InputHelper.ReadDouble("Uni qebul bali: ", 0, 700);
            cv.Skills = InputHelper.ReadList("Bacariqlar");
            cv.Companies = InputHelper.ReadList("Islediyi sirketler");

            if (cv.Companies.Count > 0)
            {
                Console.WriteLine("Ise baslama tarixi:");
                cv.WorkStartDate = ReadDate();

                Console.WriteLine("Isi bitirme tarixi (hele isleyirsinizse, bu ay):");
                cv.WorkEndDate = ReadDate();

                while (cv.WorkEndDate < cv.WorkStartDate)
                {
                    Console.WriteLine("Bitirme tarixi baslamadan evvel ola bilmez!");
                    cv.WorkEndDate = ReadDate();
                }
            }

            while (InputHelper.ReadInt("Dil elave edilsin? 1-He, 2-Yox: ", 1, 2) == 1)
            {
                Language language = new Language();
                language.Name = InputHelper.ReadText("Dil: ");
                language.Level = (LanguageLevel)InputHelper.ReadInt(
                    "Seviyye 1-A1 2-A2 3-B1 4-B2 5-C1 6-C2 7-Native: ", 1, 7);
                cv.Languages.Add(language);
            }

            cv.HasHonorsDiploma = InputHelper.ReadInt("Ferqlenme diplomu? 1-He, 2-Yox: ", 1, 2) == 1;
            cv.GitLink = InputHelper.ReadText("Git link: ");
            cv.LinkedIn = InputHelper.ReadText("LinkedIn: ");

            worker.CVs.Add(cv);
            FileService.Save(db);
            LogService.Write(worker.Username + " CV yaratdi, id: " + cv.Id);
            Console.WriteLine("CV yaradildi!");
        }

        private static DateTime ReadDate()
        {
            int year = InputHelper.ReadInt("Il: ", 1950, DateTime.Now.Year);
            int month = InputHelper.ReadInt("Ay: ", 1, 12);
            return new DateTime(year, month, 1);
        }

        private static void ShowCVs(Worker worker)
        {
            LogService.Write(worker.Username + " CV-lerine baxdi");

            if (worker.CVs.Count == 0)
                Console.WriteLine("CV yoxdur.");

            for (int i = 0; i < worker.CVs.Count; i++)
                PrintCV(worker.CVs[i]);
        }

        public static void PrintCV(CV cv)
        {
            Console.WriteLine($"\n--- CV {cv.Id} ---");
            Console.WriteLine("Ixtisas: " + cv.Specialty);
            Console.WriteLine("Mekteb: " + cv.School);
            Console.WriteLine("Bal: " + cv.UniversityScore);

            Console.WriteLine("Bacariqlar:");
            for (int j = 0; j < cv.Skills.Count; j++)
                Console.WriteLine("  " + cv.Skills[j]);

            Console.WriteLine("Sirketler:");
            for (int j = 0; j < cv.Companies.Count; j++)
                Console.WriteLine("  " + cv.Companies[j]);

            if (cv.Companies.Count > 0)
                Console.WriteLine($"Is dovru: {cv.WorkStartDate:MM.yyyy} - {cv.WorkEndDate:MM.yyyy}");

            Console.WriteLine("Diller:");
            for (int j = 0; j < cv.Languages.Count; j++)
                Console.WriteLine($"  {cv.Languages[j].Name} - {cv.Languages[j].Level}");

            Console.WriteLine("Ferqlenme diplomu: " + (cv.HasHonorsDiploma ? "Var" : "Yoxdur"));
            Console.WriteLine("Git: " + cv.GitLink);
            Console.WriteLine("LinkedIn: " + cv.LinkedIn);
        }

        private static void DeleteCV(Database db, Worker worker)
        {
            int id = InputHelper.ReadInt("Silinecek CV id: ", 1, int.MaxValue);

            for (int i = 0; i < worker.CVs.Count; i++)
            {
                if (worker.CVs[i].Id == id)
                {
                    worker.CVs.RemoveAt(i);
                    FileService.Save(db);
                    LogService.Write(worker.Username + " CV sildi, id: " + id);
                    Console.WriteLine("CV silindi.");
                    return;
                }
            }

            Console.WriteLine("Bu id ile CV tapilmadi.");
        }
    }
}
