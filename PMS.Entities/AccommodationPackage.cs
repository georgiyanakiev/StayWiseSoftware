using System;
using System.Linq;
using System.Text;
using PMS.Entities;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace PMS.Entities
{
    public class AccommodationPackage
    {
        public int ID { get; set; }

        public int? AccommodationTypeID { get; set; }
        public virtual AccommodationType AccommodationType { get; set; }
        public string Name { get; set; }
        public int NoOfRoom { get; set; }
        public decimal FeePerNight { get; set; }
        public virtual List<AccommodationPackagePicture> AccommodationPackagePicture { get; set; }
    }
}
