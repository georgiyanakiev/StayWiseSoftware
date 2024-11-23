using PMS.Areas.Dashboard.ViewModels.ReservationsViewModels;
using PMS.Entities;
using PMS.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace PMS.ViewModels
{
    public class ReservationsViewModels
    {
        public IEnumerable<ReservationType> ReservationType { get; set; }
        public List<Reservation> Reservations { get; set; }
        public string SearchTerm { get; set; }
        public int ReservationPackageID { get; set; }
        public List<Areas.Dashboard.ViewModels.ReservationsViewModels.ReservationPackage> ReservationPackages { get; set; }
        public Pager Pager { get; set; }
        public int SelectedReservationPackageID { get; set; }
        public string Name { get; set; }
        public DateTime Date { get; set; }
        public string ReservationDetails { get; set; }
        public int ReservationTypeID { get; set; }
        public int ReservationId { get; set; }

        public class ReservationPackageDetailsViewModel
        {
            public Areas.Dashboard.ViewModels.ReservationsViewModels.ReservationPackage ReservationPackage { get; set; }
        }

        public class CheckReservationAvailabilityViewModel
        {
            public Reservation ReservationsService { get; set; }

            public DateTime FromDate { get; set; }
            public DateTime ToDate { get; set; }
            public int Duration { get; set; }
            public int NoOfAdults { get; set; }
            public int ReservationNumber { get; set; }
            public int NoOfChildren { get; set; }
            public string Name { get; set; }
            public string Notes { get; set; }

            public int ReservationId { get; set; }

            [Required]
            public string GuestName { get; set; }

            [Required]
            [EmailAddress]
            public string Email { get; set; }

            [Required]
            public DateTime CheckInDate { get; set; }

            [Required]
            public DateTime CheckOutDate { get; set; }

            [Range(1, int.MaxValue)]
            public int NumberOfGuests { get; set; }

            [Required]
            public string RoomType { get; set; }

            public string SpecialRequests { get; set; }
        }
    }
}