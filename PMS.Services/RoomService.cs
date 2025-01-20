using PMS.Data;
using PMS.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PMS.Areas.Dashboard.Controllers
{
    public class RoomService
    {
        private readonly PMSContext context;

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

            return context.Housekeepings.ToList();
        }     
    }
}