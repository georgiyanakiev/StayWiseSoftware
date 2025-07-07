using System;
using System.Web;
using System.Linq;
using PMS.Entities;
using PMS.ViewModels;
using System.Collections.Generic;

namespace PMS.Areas.Dashboard.ViewModels
{
    public class AccommodationViewModels
    {
        public IEnumerable<Accommodation> Accommodations { get; set; }
        public int? AccommodationTypeID { get; set; }
        public int? AccommodationPackageID { get; set; }
        public IEnumerable<AccommodationPackage> AccommodationPackages { get; set; }
        public IEnumerable<AccommodationType> AccommodationTypes { get; set; }
        public string SearchTerm { get; set; }

        public Pager Pager { get; set; }
    }

    public class AccommodationActionModel
    {
        public int ID { get; set; }

        public int? AccommodationPackageID { get; set; }
        public int? AccommodationTypeID { get; set; }
        public AccommodationPackage AccommodationPackage { get; set; }
        public IEnumerable<AccommodationType> AccommodationTypes { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public IEnumerable<AccommodationPackage> AccommodationPackages { get; set; }
    }
}