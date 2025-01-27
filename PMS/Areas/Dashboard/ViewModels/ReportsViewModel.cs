using System;
using System.Web;
using System.Linq;
using PMS.Entities;
using PMS.ViewModels;
using System.Collections.Generic;

namespace PMS.Areas.Dashboard.ViewModels
{
    public class ReportsViewModels
    {
        public IEnumerable<Reservation> Reservations { get; set; }

        public int? ReservationPackageID { get; set; }
        public IEnumerable<ReservationPackage> ReservationPackages { get; set; }
        public string SearchTerm { get; set; }

        public Pager Pager { get; set; }
        public ReservationType ReservationType { get; set; }
        public int SelectedReservationPackageID { get; set; }
        public string PaymentMethod { get; set; }
        public string Name { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int Children { get; set; }
        public int Adults { get; set; }
        public int TodayCheckIns { get; set; }
        public int TodayCheckOuts { get; set; }
        public int AvailableRooms { get; set; }
        public int DirtyRooms { get; set; }
        public int OccupiedRooms { get; set; }
        public int Bookings { get; set; }
        public int NoShowReservations { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<string> Notices { get; set; } = new List<string>(); // List to hold all notices
        public string NewNotice { get; set; } // Property for the new notice input

    }
}