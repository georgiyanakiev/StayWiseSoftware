using PMS.Data;
using PMS.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;

namespace PMS.Services
{
    public class HousekeepingService
    {
        public IEnumerable<Housekeeping> GetAllHousekeepings()
        {
            var context = new PMSContext();

            return context.Housekeepings.ToList();
        }

        public IEnumerable<Housekeeping> GetAllHousekeepingsByHousekeepingsID(int housekeepingID)
        {
            var context = new PMSContext();

            return context.Housekeepings.Where(x => x.ID == housekeepingID).ToList();
        }

        public IEnumerable<Housekeeping> SearchHousekeepings(string searchTerm, int? housekeepingID, int page, int recordSize)
        {
            var context = new PMSContext();

            var housekeepings = context.Housekeepings.AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                housekeepings = housekeepings.Where(a => a.RoomNo.ToLower().Contains(searchTerm.ToLower()));
            }

            if (housekeepingID.HasValue && housekeepingID.Value > 0)
            {
                housekeepings = housekeepings.Where(a => a.housekeepingID == housekeepingID.Value);
            }

            var skip = (page - 1) * recordSize;

            return housekeepings.OrderBy(x => x.housekeepingID).Skip(skip).Take(recordSize).ToList();
        }

        public int SearchHousekeepingsCount(string searchTerm, int? housekeepingID)
        {
            var context = new PMSContext();

            var housekeepings = context.Housekeepings.AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                housekeepings = housekeepings.Where(a => a.RoomNo.ToLower().Contains(searchTerm.ToLower()));
            }

            if (housekeepingID.HasValue && housekeepingID.Value > 0)
            {
                housekeepings = housekeepings.Where(a => a.housekeepingID == housekeepingID.Value);
            }

            return housekeepings.Count();
        }

        public Housekeeping GetHousekeepingByID(int ID)
        {
            using (var context = new PMSContext())
            {
                return context.Housekeepings.Find(ID);
            }
        }

        public static List<Housekeeping> GetAllHousekeepingTasks(string searchTerm = null)
        {
            using (var context = new PMSContext())
            {
                var query = context.Housekeepings.AsQueryable();

                if (!string.IsNullOrEmpty(searchTerm))
                {
                    query = query.Where(h => h.RoomNo.Contains(searchTerm) || h.Assignee.Contains(searchTerm));
                }

                return query.ToList() ?? new List<Housekeeping>(); // Return an empty list if null
            }
        }

        public bool SaveHousekeeping(Housekeeping housekeeping)
        {
            var context = new PMSContext();

            context.Housekeepings.Add(housekeeping);

            return context.SaveChanges() > 0;
        }

        public bool UpdateHousekeeping(Housekeeping housekeeping)
        {
            var context = new PMSContext();

            context.Entry(housekeeping).State = System.Data.Entity.EntityState.Modified;

            return context.SaveChanges() > 0;
        }

        public bool DeleteHousekeeping(Housekeeping housekeeping)
        {
            var context = new PMSContext();

            context.Entry(housekeeping).State = System.Data.Entity.EntityState.Deleted;

            return context.SaveChanges() > 0;
        }

        public List<Housekeeping> SearchHousekeepingTasks(string searchTerm, int? roomID, int page, int recordSize)
        {
            var context = new PMSContext();

            var housekeepings = context.Housekeepings.AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                housekeepings = housekeepings.Where(a => a.Type.ToLower().Contains(searchTerm.ToLower()));
            }

            if (roomID.HasValue && roomID.Value > 0)
            {
                housekeepings = housekeepings.Where(a => a.ID == roomID.Value);
            }

            var skip = (page - 1) * recordSize;

            return housekeepings.OrderBy(x => x.ID).Skip(skip).Take(recordSize).ToList();
        }

        public int SearchHousekeepingTasksCount(string searchTerm, int? roomID)
        {
            var context = new PMSContext();

            var housekeepings = context.Housekeepings.AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                housekeepings = housekeepings.Where(a => a.Type.ToLower().Contains(searchTerm.ToLower()));
            }

            if (roomID.HasValue && roomID.Value > 0)
            {
                housekeepings = housekeepings.Where(a => a.ID == roomID.Value);
            }

            return housekeepings.Count();
        }
    }
}