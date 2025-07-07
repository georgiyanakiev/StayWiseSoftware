using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace PMS.Entities
{
   public class Accommodation
    {
        public int ID { get; set; }
        public int AccommodationPackageID { get; set; }
        public int? AccommodationTypeID { get; set; }
        public virtual AccommodationPackage AccommodationPackage { get; set; }
        public virtual AccommodationType AccommodationType { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public List<AccommodationPicture> AccommodationPicture { get; set; }



    }
}
