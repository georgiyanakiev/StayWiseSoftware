using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace PMS.Entities
{
    public class Housekeeping
    {
        public string Type { get; set; }
        public string RoomNo { get; set; }
        public string Building { get; set; }
        public string Floor { get; set; }
        public string Section { get; set; }
        public string GuestStatus { get; set; }
        public RoomStatus RoomStatus { get; set; }
        public string RoomType { get; set; }
        public string Status { get; set; }
        public string Assignee { get; set; }
        public string Layout { get; set; }
        public string Articles { get; set; }
        public string Services { get; set; }
        public string Notes { get; set; }
        public int ID { get; set; }
        public int housekeepingID { get; set; }
    }
}
