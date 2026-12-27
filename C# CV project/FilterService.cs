using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__CV_project
{
    using System.Linq;

    public static class FilterService
    {
        private static bool Match(string value, string search)
        {
            return search == "0" || value.ToLowerInvariant().Contains(search.ToLowerInvariant());
        }

        private static bool MatchList(List<string> list, string search)
        {
            return search == "0" || list.Any(item => Match(item, search));
        }

        public static void SearchVacancies(Database db, Worker worker)
        {
            Console.WriteLine("Filteri kecmek ucun 0 yazin");
            string title = InputHelper.ReadText("Vakansiya adi: ");
            string city = InputHelper.ReadText("Seher: ");
            string skill = InputHelper.ReadText("Bacariq: ");
            double minSalary = InputHelper.ReadDouble("Minimum maas: ", 0, 100000);

            LogService.Write(worker.Username + " vakansiya axtardi");

            List<Vacancy> result = db.Employers
                .SelectMany(e => e.Vacancies)
                .Where(v => Match(v.Title, title))
                .Where(v => Match(v.City, city))
                .Where(v => MatchList(v.RequiredSkills, skill))
                .Where(v => v.Salary >= minSalary)
                .ToList();

            if (result.Count == 0)
                Console.WriteLine("Hec ne tapilmadi.");

            foreach (Vacancy v in result)
                Console.WriteLine($"{v.Id}. {v.Title} - {v.City} - {v.Salary} AZN");
        }

        public static void SearchCVs(Database db, Employer employer)
        {
            Console.WriteLine("Filteri kecmek ucun 0 yazin");
            string specialty = InputHelper.ReadText("Ixtisas: ");
            string city = InputHelper.ReadText("Seher: ");
            string skill = InputHelper.ReadText("Bacariq: ");
            double minScore = InputHelper.ReadDouble("Minimum bal: ", 0, 700);

            LogService.Write(employer.Username + " CV axtardi");
            bool found = false;

            foreach (Worker w in db.Workers.Where(w => Match(w.City, city)))
            {
                var cvs = w.CVs.Where(cv =>
                    Match(cv.Specialty, specialty) &&
                    MatchList(cv.Skills, skill) &&
                    cv.UniversityScore >= minScore);

                foreach (CV cv in cvs)
                {
                    Console.WriteLine($"\n{w.Name} {w.Surname}, {w.Age} yas, {w.City}, {w.Phone}");
                    WorkerMenu.PrintCV(cv);
                    found = true;
                }
            }

            if (!found)
                Console.WriteLine("Hec ne tapilmadi.");
        }
    }
}
