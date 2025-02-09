using System;
using System.Web;
using System.Linq;
using PMS.Entities;
using PMS.ViewModels;
using System.Collections.Generic;

namespace PMS.Areas.Dashboard.ViewModels
{
    public class TaskViewModel
    {   
        public int ID { get; set; }
        public string TaskName { get; set; }
        public string TaskNumber { get; set; }
        public string Priority { get; set; }
        public string Status { get; set; }
        public string Assignee { get; set; }
        public DateTime Deadline { get; set; }
        public string SearchTerm { get; set; }
        public Pager Pager { get; set; }
        public IEnumerable<Task> Tasks { get; set; }
    }

    public class TaskActionModel
    {
        public int ID { get; set; }
        public string TaskName { get; set; }
        public string TaskNumber { get; set; }
        public string Priority { get; set; }
        public string Status { get; set; }
        public string Assignee { get; set; }
        public DateTime Deadline { get; set; }
        public string SearchTerm { get; set; }
        public Pager Pager { get; set; }

        public IEnumerable<Task> Tasks { get; set; }
        public IEnumerable<AccommodationType> AccommodationTypes { get; set; }
        public int? AccommodationTypeID { get; set; }
        public IEnumerable<AccommodationPackage> AccommodationPackages { get; internal set; }


    }
}