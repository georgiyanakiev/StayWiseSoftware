using System;
using System.Web;
using System.Linq;
using PMS.Entities;
using PMS.ViewModels;
using System.Collections.Generic;

namespace PMS.Areas.Dashboard.ViewModels
{
    public class AssignRoomTypeModel
    {
        public int ReservationId { get; set; }
        public int AccommodationTypeId { get; set; }
    }

}