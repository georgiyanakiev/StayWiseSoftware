using PMS.Entities;
using PMS.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PMS.Areas.Dashboard.ViewModels
{
    public class ReservationPackagesListingModels                
    {
        public IEnumerable<Reservation> Reservations { get; set; }

        public int? ReservationPackageID { get; set; }
        public IEnumerable<ReservationPackage> ReservationPackages { get; set; }
        public string SearchTerm { get; set; }

        public Pager Pager { get; set; }

        public IEnumerable<ReservationType> ReservationTypes { get; set; }
        public int? ReservationTypeID { get; set; }
    }

    public class ReservationPackagesActionModel
    {
        public int ID { get; set; }

        public int ReservationPackageID { get; set; }
        public ReservationPackage ReservationPackage { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public IEnumerable<ReservationPackage> ReservationPackages { get; set; }
        public int? ReservationTypeID { get; set; }
        public int NoOfRoom { get; set; }
        public decimal FeePerNight { get; set; }
        public List<ReservationPackagePicture> ReservationPackagePictures { get; set; }
        public IEnumerable<ReservationType> ReservationTypes { get; set; }
        public string PictureIDs { get; set; }
    }
}