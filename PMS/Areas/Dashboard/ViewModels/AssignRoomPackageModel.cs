using System;
using System.Web;
using System.Linq;
using PMS.Entities;
using PMS.ViewModels;
using System.Collections.Generic;

namespace PMS.Areas.Dashboard.ViewModels
{
    public class AssignRoomPackageModel
    {
        public int ReservationId { get; set; }
        public int AccommodationPackageId { get; set; }
    }

}