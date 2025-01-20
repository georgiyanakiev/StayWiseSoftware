using PMS.Entities;
using PMS.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PMS.Areas.Dashboard.ViewModels
{
    public class HousekeepingViewModels
    {
        public string Type { get; set; }
        public string RoomNo { get; set; }
        public string Building { get; set; }
        public string Floor { get; set; }
        public string Section { get; set; }
        public string GuestStatus { get; set; }
        public string RoomType { get; set; }
        public string Status { get; set; }
        public string Assignee { get; set; }
        public string Layout { get; set; }
        public string Articles { get; set; }
        public string Services { get; set; }
        public string Notes { get; set; }
        public string SearchTerm { get; set; }
        public Pager Pager { get; set; }
        public string Housekeeping { get; set; }
        public IEnumerable<Housekeeping> Housekeepings { get; set; }
        public List<Housekeeping> HousekeepingTasks { get; set; }

        public IEnumerable<Reservation> Reservation { get; set; }

        public IEnumerable<AccommodationType> AccommodationTypes { get; set; }
        public int? AccommodationTypeID { get; set; }
        public IEnumerable<AccommodationPackage> AccommodationPackages { get; internal set; }
        public int ID { get; set; }
        public int? RoomID { get; internal set; }
        public object Rooms { get; internal set; }
    }

    public class HousekeepingActionModel
    {
        public int ID { get; set; }
        public string Type { get; set; }
        public string RoomNo { get; set; }
        public string Building { get; set; }
        public string Floor { get; set; }
        public string Section { get; set; }
        public string GuestStatus { get; set; }
        public string RoomType { get; set; }
        public string Status { get; set; }
        public string Assignee { get; set; }
        public string Layout { get; set; }
        public string Articles { get; set; }
        public string Services { get; set; }
        public string Notes { get; set; }

        public IEnumerable<AccommodationType> AccommodationTypes { get; set; }
        public string SearchTerm { get; set; }
        public int? AccommodationTypeID { get; set; }
        public IEnumerable<AccommodationPackage> AccommodationPackages { get; internal set; }


    }
}