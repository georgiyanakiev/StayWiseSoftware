using PMS.Areas.Dashboard.ViewModels.ReservationsViewModels;
using PMS.Data;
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
        public int SelectedPackageId { get; set; }
        public string AvailableMarkets { get; set; }
        public List<Reservation> Reservations { get; set; }

        [StringLength(100, ErrorMessage = "Search term cannot exceed 100 characters.")]
        public string SearchTerm { get; set; }

        public int ReservationPackageID { get; set; }

        public List<Areas.Dashboard.ViewModels.ReservationsViewModels.ReservationPackage> ReservationPackages { get; set; }

        public Pager Pager { get; set; }

        public int SelectedReservationPackageID { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Date is required.")]
        public DateTime Date { get; set; }

        [StringLength(500, ErrorMessage = "Reservation details cannot exceed 500 characters.")]
        public string ReservationDetails { get; set; }

        [Required(ErrorMessage = "Reservation ID is required.")]
        public int ReservationId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Reservation number must be a positive integer.")]
        public int ReservationNumber { get; set; }

        [StringLength(50, ErrorMessage = "Account cannot exceed 50 characters.")]
        public string Account { get; set; }

        [StringLength(100, ErrorMessage = "Group name cannot exceed 100 characters.")]
        public string GroupName { get; set; }

        [StringLength(50, ErrorMessage = "Market cannot exceed 50 characters.")]
        public string Market { get; set; }

        [StringLength(50, ErrorMessage = "Source cannot exceed 50 characters.")]
        public string Source { get; set; }

        [Range(1, 365, ErrorMessage = "Length of stay must be between 1 and 365.")]
        public int LengthofStay { get; set; }

        [Required(ErrorMessage = "Reservation type ID is required.")]
        public int ReservationTypeID { get; set; }

        [Required(ErrorMessage = "Rooms is required.")]
        public List<RoomType> Rooms { get; set; } // Make sure this is defined
        [Required(ErrorMessage = "AvailableRooms is required.")]
        public List<AvailableRoom> AvailableRooms { get; set; } // Make sure this is defined

        [StringLength(20, ErrorMessage = "Status cannot exceed 20 characters.")]
        public string Status { get; set; }
        public IEnumerable<ReservationType> RoomTypeID { get; internal set; }

        public class RoomTypeViewModel
        {
            public int ID { get; set; }
            public string Type { get; set; }
        }

        public class PackageViewModel
        {
            public int ID { get; set; }
            public string Name { get; set; }
        }
        public class ReservationPackageDetailsViewModel
        {
            public Areas.Dashboard.ViewModels.ReservationsViewModels.ReservationPackage ReservationPackage { get; set; }
        }

        public class CheckReservationAvailabilityViewModel
        {
            public Reservation ReservationsService { get; set; }

            [Required(ErrorMessage = "From date is required.")]
            public DateTime FromDate { get; set; }

            [Required(ErrorMessage = "To date is required.")]
            public DateTime ToDate { get; set; }

            [Range(1, 30, ErrorMessage = "Duration must be between 1 and 30 days.")]
            public int Duration { get; set; }

            [Range(1, 10, ErrorMessage = "Number of adults must be between 1 and 10.")]
            public int NoOfAdults { get; set; }

            [Range(0, 10, ErrorMessage = "Number of children must be between 0 and 10.")]
            public int NoOfChildren { get; set; }

            [Required(ErrorMessage = "Name is required.")]
            [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
            public string Name { get; set; }

            [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters.")]
            public string Notes { get; set; }

            [Required(ErrorMessage = "Guest name is required.")]
            [StringLength(100, ErrorMessage = "Guest name cannot exceed 100 characters.")]
            public string GuestName { get; set; }

            [Required(ErrorMessage = "Email is required.")]
            [EmailAddress(ErrorMessage = "Invalid email address.")]
            public string Email { get; set; }

            [Required(ErrorMessage = "Check-in date is required.")]
            public DateTime CheckInDate { get; set; }

            [Required(ErrorMessage = "Check-out date is required.")]
            public DateTime CheckOutDate { get; set; }

            [Range(1, 10, ErrorMessage = "Number of guests must be between 1 and 10.")]
            public int NumberOfGuests { get; set; }

            [Required(ErrorMessage = "Room type is required.")]
            [StringLength(50, ErrorMessage = "Room type cannot exceed 50 characters.")]
            public string RoomType { get; set; }

            [StringLength(500, ErrorMessage = "Special requests cannot exceed 500 characters.")]
            public string SpecialRequests { get; set; }
        }

    }
}