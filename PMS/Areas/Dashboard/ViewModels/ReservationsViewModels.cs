using System;
using System.Web;
using System.Linq;
using PMS.Entities;
using PMS.ViewModels;
using System.Collections.Generic;

namespace PMS.Areas.Dashboard.ViewModels
{
    public class ReservationViewModels
    {
        public IEnumerable<Reservation> Reservations { get; set; }
        public AccommodationType AccommodationType { get; set; }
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
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public int ID { get; set; }
        public IEnumerable<Accommodation> Accommodations { get; set; }
        public int? AccommodationPackageID { get; set; }
        public IEnumerable<AccommodationPackage> AccommodationPackages { get; set; }
        public IEnumerable<Accommodation> Accommodation { get; set; }
        public IEnumerable<AccommodationType> AccommodationTypes { get; set; }
        public int? AccommodationTypeID { get; set; }

    }

    public class ReservationActionModel
    {
        public int ID { get; set; }

        public int ReservationPackageID { get; set; }
        public ReservationPackage ReservationPackage { get; set; }

        public string Name { get; set; }
        public string Description { get; set; }

        public IEnumerable<ReservationPackage> ReservationPackages { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public string ReservationNumber { get; set; }
        public int RoomNumber { get; set; }
        public string Account { get; set; }
        public int LengthOfStay { get; set; }
        public int Children { get; set; }
        public int Adults { get; set; }
        public decimal FeePerNight { get; set; }
        public string Source { get; set; }
        public string ReservationStatus { get; set; }
        public decimal TotalAmount { get; set; }
        public string PaymentMethod { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }     
        public IEnumerable<AccommodationPackage> AccommodationPackages { get; set; }
        public int? AccommodationPackageID { get; set; }
        public int? AccommodationID { get; set; }
        public IEnumerable<Accommodation> Accommodation { get; set; }
        public int? AccommodationTypeID { get; set; }
        public IEnumerable<AccommodationType> AccommodationTypes { get; set; }
        public string SearchTerm { get; set; }
        public RoomStatus RoomStatus { get; set; }
        public decimal DepositAmount { get; set; }
        public string PaymentMethodId { get; set; }
        public string PaymentIntentId { get; set; }
        public string StripePaymentMethodId { get; set; }
        public string StripeClientSecret { get; set; }
    }
    }