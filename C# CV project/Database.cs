using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__CV_project
{
    public class Database
    {
        public List<Worker> Workers { get; set; } = new List<Worker>();
        public List<Employer> Employers { get; set; } = new List<Employer>();
    }
}
