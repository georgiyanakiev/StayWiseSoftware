using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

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
        public DateTime Deadline { get; set; }
    }
}
