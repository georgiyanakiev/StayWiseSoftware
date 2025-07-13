using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace PMS.Entities
{
    public class Reservation
    {
        public int ID { get; set; }
        public int ReservationPackageID { get; set; }
        public virtual ReservationPackage ReservationPackage { get; set; }
        public string Name { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public string ReservationNumber { get; set; }
        public int RoomNumber { get; set; }
        public string Account { get; set; }
        public int LengthOfStay { get; set; }
        public string Source { get; set; }
        public string ReservationStatus { get; set; }
        public string Description { get; set; }

        public List<ReservationPicture> ReservationPicture { get; set; }
        public decimal FeePerNight { get; set; }
        public int? Adults { get; set; }
        public int? Children { get; set; }
        public decimal TotalAmount { get; set; }
        public string PaymentMethod { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
  
        public int? AccommodationID { get; set; }
        public virtual Accommodation Accommodation { get; set; }
        public int? AccommodationPackageID { get; set; }
        public virtual AccommodationPackage AccommodationPackage { get; set; }
        public int? AccommodationTypeID { get; set; }
        public virtual AccommodationType AccommodationType { get; set; }
        public RoomStatus RoomStatus { get; set; }
        public string PaymentIntentId { get; set; }
        public DateTime? PaymentDate { get; set; }
        public string StripeCustomerId { get; set; }
        public string PaymentStatus { get; set; }
    }
}
