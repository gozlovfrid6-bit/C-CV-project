using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__CV_project
{
    public class CV
    {
        public int Id { get; set; }
        public string Specialty { get; set; } = "";
        public string School { get; set; } = "";
        public double UniversityScore { get; set; }
        public List<string> Skills { get; set; } = new List<string>();
        public List<string> Companies { get; set; } = new List<string>();
        public DateTime WorkStartDate { get; set; }
        public DateTime WorkEndDate { get; set; }
        public List<Language> Languages { get; set; } = new List<Language>();
        public bool HasHonorsDiploma { get; set; }
        public string GitLink { get; set; } = "";
        public string LinkedIn { get; set; } = "";
    }

    public class Language
    {
        public string Name { get; set; } = "";
        public LanguageLevel Level { get; set; }
    }
}
