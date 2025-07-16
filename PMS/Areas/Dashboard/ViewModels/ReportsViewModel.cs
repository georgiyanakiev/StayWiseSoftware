using System;
using System.Web;
using System.Linq;
using PMS.Entities;
using PMS.ViewModels;
using System.Collections.Generic;
using PMS.Areas.Dashboard.Controllers;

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
        public int? SelectedReservationPackageID { get; set; }
        public string PaymentMethod { get; set; }
        public string Name { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int? Children { get; set; }
        public int? Adults { get; set; }
        public int? TodayCheckIns { get; set; }
        public int? TodayCheckOuts { get; set; }
        public int? AvailableRooms { get; set; }
        public int? DirtyRooms { get; set; }
        public string RoomStatus { get; set; }
        public int? OccupiedRooms { get; set; }
        public int? Bookings { get; set; }
        public int? NoShowReservations { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
        public IEnumerable<Task> Tasks { get; set; }
        public IEnumerable<Housekeeping> Housekeepings { get; set; }
        public int? Count { get; set; }

        public decimal WeeklyRevenue { get; set; }
        public decimal MonthlyRevenue { get; set; }
        public decimal AnnualRevenue { get; set; }

        public List<decimal> RevenueData { get; set; }
        public List<string> RevenueLabels { get; set; }

        public List<int> BookingChannelData { get; set; }
        public List<string> BookingChannelLabels { get; set; }

        public List<int> DemographicData { get; set; }
        public List<string> DemographicLabels { get; set; }
    }

}