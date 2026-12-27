using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__CV_project
{
    public class Vacancy
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string City { get; set; } = "";
        public double Salary { get; set; }
        public List<string> RequiredSkills { get; set; } = new List<string>();
        public List<JobApplication> Applications { get; set; } = new List<JobApplication>();
    }

    public class JobApplication
    {
        public int WorkerId { get; set; }
        public int CVId { get; set; }
        public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;
    }

    public class Notification
    {
        public string Message { get; set; } = "";
        public DateTime Date { get; set; }
        public bool IsRead { get; set; }
    }
}
