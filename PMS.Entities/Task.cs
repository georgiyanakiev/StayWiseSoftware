using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Entities
{
    public class Task
    {
        public int ID { get; set; }
        public string TaskName { get; set; }
        public string TaskNumber { get; set; }
        public string Priority { get; set; }
        public string Status { get; set; }
        public string Assignee { get; set; }
        public DateTime Deadline { get; set; } = new DateTime(1753, 1, 1);
    }
}
