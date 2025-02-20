using System;
using System.Web;
using System.Linq;
using PMS.Entities;
using PMS.ViewModels;
using System.Collections.Generic;

namespace PMS.Areas.Dashboard.ViewModels
{
    public class ReservationTypesListingModels
    {
        public IEnumerable<Reservation> Reservations { get; set; }

        public int? ReservationPackageID { get; set; }
        public IEnumerable<ReservationPackage> ReservationPackages { get; set; }
        public string SearchTerm { get; set; }

        public Pager Pager { get; set; }
        public IEnumerable<ReservationType> ReservationTypes { get; set; }

    }

    public class ReservationTypeActionModel
    {
        public int ID { get; set; }

        public int ReservationPackageID { get; set; }
        public ReservationPackage ReservationPackage { get; set; }

        public string Name { get; set; }
        public string Description { get; set; }

        public IEnumerable<ReservationPackage> ReservationPackages { get; set; }
    }
}