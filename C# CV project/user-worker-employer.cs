using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__CV_project
{
    public abstract class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public UserRole Role { get; set; }
        public string Name { get; set; } = "";
        public string Surname { get; set; } = "";
        public string City { get; set; } = "";
        public string Phone { get; set; } = "";
        public int Age { get; set; }
        public List<Notification> Notifications { get; set; } = new List<Notification>();
    }

    public class Worker : User
    {
        public List<CV> CVs { get; set; } = new List<CV>();
    }

    public class Employer : User
    {
        public List<Vacancy> Vacancies { get; set; } = new List<Vacancy>();
    }
}
