using PMS.Areas.Dashboard.ViewModels.ReservationsViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Entities
{
    public class Reservation
    {

        public IEnumerable<ReservationType> ReservationTypeID;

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
        public DateTime Date { get; set; }
        public string ReservationDetails { get; set; }
        public string Name { get; set; }
        public string Account { get; set; }
        public string GroupName { get; set; }
        public string Market { get; set; }
        public string Source { get; set; }
        public DateTime FirstArrivalDate { get; set; }
        public int LengthOfStay { get; set; }
        public int LengthofStay { get; set; }
        public int RoomTypeID { get; set; }
        public int PackageId { get; set; }
        public string Status { get; set; }
        public int ReservationNumber { get; set; }
        public int SelectedPackageId { get; set; }
    }
}
