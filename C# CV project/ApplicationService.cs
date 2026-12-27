using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__CV_project
{
    public static class ApplicationService
    {
        public static void Apply(Database db, Worker worker)
        {
            if (worker.CVs.Count == 0)
            {
                Console.WriteLine("Evvelce CV yaradin!");
                return;
            }

            for (int i = 0; i < db.Employers.Count; i++)
            {
                for (int j = 0; j < db.Employers[i].Vacancies.Count; j++)
                {
                    Vacancy v = db.Employers[i].Vacancies[j];
                    Console.WriteLine($"{v.Id}. {v.Title} - {v.City} - {v.Salary} AZN");
                }
            }

            int vacancyId = InputHelper.ReadInt("Vakansiya id (0-geri): ", 0, int.MaxValue);
            if (vacancyId == 0)
                return;

            for (int i = 0; i < db.Employers.Count; i++)
            {
                Employer employer = db.Employers[i];

                for (int j = 0; j < employer.Vacancies.Count; j++)
                {
                    Vacancy vacancy = employer.Vacancies[j];

                    if (vacancy.Id != vacancyId)
                        continue;

                    for (int k = 0; k < vacancy.Applications.Count; k++)
                    {
                        if (vacancy.Applications[k].WorkerId == worker.Id)
                        {
                            Console.WriteLine("Artiq muraciet etmisiniz!");
                            return;
                        }
                    }

                    for (int k = 0; k < worker.CVs.Count; k++)
                        Console.WriteLine($"CV {worker.CVs[k].Id}: {worker.CVs[k].Specialty}");

                    int cvId = InputHelper.ReadInt("CV id: ", 1, int.MaxValue);

                    if (FindCV(worker, cvId) == null)
                    {
                        Console.WriteLine("CV tapilmadi!");
                        return;
                    }

                    JobApplication application = new JobApplication();
                    application.WorkerId = worker.Id;
                    application.CVId = cvId;
                    vacancy.Applications.Add(application);

                    NotificationService.Send(employer,
                        $"{worker.Name} {worker.Surname} '{vacancy.Title}' vakansiyasina muraciet etdi");
                    FileService.Save(db);
                    LogService.Write(worker.Username + " muraciet etdi, vakansiya id: " + vacancy.Id);
                    Console.WriteLine("Muraciet gonderildi!");
                    return;
                }
            }

            Console.WriteLine("Vakansiya tapilmadi!");
        }

        public static void Review(Database db, Employer employer)
        {
            LogService.Write(employer.Username + " muracietlere baxdi");
            bool found = false;

            for (int i = 0; i < employer.Vacancies.Count; i++)
            {
                Vacancy vacancy = employer.Vacancies[i];

                for (int j = 0; j < vacancy.Applications.Count; j++)
                {
                    JobApplication application = vacancy.Applications[j];

                    if (application.Status != ApplicationStatus.Pending)
                        continue;

                    Worker? worker = FindWorker(db, application.WorkerId);
                    if (worker == null)
                        continue;

                    CV? cv = FindCV(worker, application.CVId);
                    if (cv == null)
                        continue;

                    found = true;
                    Console.WriteLine($"\nVakansiya: {vacancy.Title}");
                    Console.WriteLine($"{worker.Name} {worker.Surname}, {worker.Age} yas, {worker.City}, {worker.Phone}");
                    WorkerMenu.PrintCV(cv);

                    int choice = InputHelper.ReadInt("1-Qebul et 2-Redd et 0-Sonra: ", 0, 2);
                    if (choice == 0)
                        continue;

                    application.Status = choice == 1
                        ? ApplicationStatus.Accepted
                        : ApplicationStatus.Rejected;

                    string result = choice == 1 ? "qebul edildi" : "redd edildi";
                    NotificationService.Send(worker, $"'{vacancy.Title}' muracietiniz {result}");
                    FileService.Save(db);
                    LogService.Write(employer.Username + ": muraciet " + result);
                }
            }

            if (!found)
                Console.WriteLine("Gozleyen muraciet yoxdur.");
        }

        private static Worker? FindWorker(Database db, int id)
        {
            for (int i = 0; i < db.Workers.Count; i++)
            {
                if (db.Workers[i].Id == id)
                    return db.Workers[i];
            }
            return null;
        }

        private static CV? FindCV(Worker worker, int id)
        {
            for (int i = 0; i < worker.CVs.Count; i++)
            {
                if (worker.CVs[i].Id == id)
                    return worker.CVs[i];
            }
            return null;
        }
    }
}
