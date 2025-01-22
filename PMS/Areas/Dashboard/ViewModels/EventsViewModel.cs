using PMS.Entities;
using PMS.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PMS.Areas.Dashboard.ViewModels
{
    public class EventsViewModel
    {
        public int ID { get; set; }
        public int EventId { get; set; }
        public string EventName { get; set; }
        public string EventNumber { get; set; }
        public string Type { get; set; }
        public string Booker { get; set; }
        public string Company { get; set; }
        public DateTime From { get; set; }
        public DateTime To { get; set; }
        public string Status { get; set; }
        public string Packages { get; set; }
        public string Atendees { get; set; }
        public string HouseAccount { get; set; }
        public string HAStatus { get; set; }
        public string SearchTerm { get; set; }
        public Pager Pager { get; set; }

        public IEnumerable<Housekeeping> Housekeepings { get; set; }
        public IEnumerable<Event> Events { get; set; }
        public IEnumerable<Reservation> Reservation { get; set; }
        public string EventScheduled { get; set; }
        public IEnumerable<AccommodationType> AccommodationTypes { get; set; }
        public int? AccommodationTypeID { get; set; }
        public IEnumerable<AccommodationPackage> AccommodationPackages { get; set; }
        public int? RoomID { get; set; }
        public string Rooms { get; set; }
    }

    public class EventsActionModel
    {
        public int ID { get; set; }
        public int EventId { get; set; }
        public string EventName { get; set; }
        public string EventNumber { get; set; }
        public string Type { get; set; }
        public string Booker { get; set; }
        public string Company { get; set; }
        public DateTime From { get; set; }
        public DateTime To { get; set; }
        public string Status { get; set; }
        public string Packages { get; set; }
        public string Atendees { get; set; }
        public string HouseAccount { get; set; }
        public string HAStatus { get; set; }
        public IEnumerable<Event> Events { get; set; }
        public IEnumerable<AccommodationType> AccommodationTypes { get; set; }
        public string SearchTerm { get; set; }
        public int? AccommodationTypeID { get; set; }
        public IEnumerable<AccommodationPackage> AccommodationPackages { get; set; }
        
    }
}