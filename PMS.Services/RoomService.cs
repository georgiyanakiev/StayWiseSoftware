using System;
using PMS.Data;
using System.Linq;
using PMS.Entities;
using System.Data.Entity;
using System.Collections.Generic;

namespace PMS.Areas.Dashboard.Controllers
{
    public class RoomService
    {
        
        public RoomService()
        {
        }

        // Constructor to initialize the database context
        public RoomService(PMSContext context)
        {
            context = new PMSContext(); // Fixing the assignment issue
        }

        public IEnumerable<Housekeeping> GetAllRooms()
        {
            var context = new PMSContext();

            return context.Housekeepings
                 .Include(h => h.Accommodation)
                 .Include(h => h.AccommodationType)
                .ToList();
        }     
    }
}