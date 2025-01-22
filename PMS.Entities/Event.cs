using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Entities
{
    public class Event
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
    }
}
