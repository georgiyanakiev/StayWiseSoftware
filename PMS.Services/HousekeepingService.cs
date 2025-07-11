using System;
using PMS.Data;
using System.Linq;
using PMS.Entities;
using System.Data.Entity;
using System.Collections.Generic;

namespace PMS.Services
{
    public class HousekeepingService
    {
        public IEnumerable<Housekeeping> GetAllHousekeepings()
        {
            using (var context = new PMSContext())
            {
                return context.Housekeepings
                              .Include(h => h.Accommodation)
                              .Include(h => h.AccommodationType)                            
                              .ToList();
            }
        }

        public IEnumerable<Housekeeping> GetAllHousekeepingsByHousekeepingsID(int housekeepingID)
        {
            using (var context = new PMSContext())
            {
                return context.Housekeepings
                              .Include(h => h.Accommodation)
                              .Include(h => h.AccommodationType)                            
                              .ToList();
            }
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

            return housekeepings
                .Include(h => h.Accommodation) // Loads related accommodations
                .Include(h => h.AccommodationType)
                .OrderBy(x => x.housekeepingID).Skip(skip).Take(recordSize).ToList();
        }

        public int SearchHousekeepingsCount(string searchTerm, int? housekeepingID)
        {
            var context = new PMSContext();

            var housekeepings = context.Housekeepings.AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                housekeepings = housekeepings.Where(a =>
                           a.Accommodation.Name.Contains(searchTerm) ||
                           a.Type.Contains(searchTerm) ||
                           a.RoomNo.ToLower().Contains(searchTerm.ToLower()));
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
                return context.Housekeepings
                       .Include(h => h.Accommodation)
                       .Include(h => h.AccommodationType)
                       .FirstOrDefault(h => h.ID == ID);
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

        public bool UpdateHousekeeping(Housekeeping updatedHousekeeping)
        {
            using (var context = new PMSContext())
            {
                var existing = context.Housekeepings
                    .Include(h => h.Accommodation) // Loads related accommodations
                    .Include(h => h.AccommodationType)
                    .FirstOrDefault(h => h.ID == updatedHousekeeping.ID);

                if (existing == null)
                    throw new Exception("Housekeeping not found or unauthorized.");

                // Update properties
                existing.Type = updatedHousekeeping.Type;
                existing.AccommodationID = updatedHousekeeping.AccommodationID;
                existing.Building = updatedHousekeeping.Building;
                existing.Floor = updatedHousekeeping.Floor;
                existing.Section = updatedHousekeeping.Section;
                existing.GuestStatus = updatedHousekeeping.GuestStatus;
                existing.AccommodationTypeID = updatedHousekeeping.AccommodationTypeID;
                existing.Status = updatedHousekeeping.Status;
                existing.Assignee = updatedHousekeeping.Assignee;
                existing.Layout = updatedHousekeeping.Layout;
                existing.Articles = updatedHousekeeping.Articles;
                existing.Services = updatedHousekeeping.Services;
                existing.Notes = updatedHousekeeping.Notes;

                return context.SaveChanges() > 0;
            }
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

            var housekeepings = context.Housekeepings
                         .Include(h => h.Accommodation)
                         .Include(h => h.AccommodationType)
                         .AsQueryable();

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

            var housekeepings = context.Housekeepings
                     .Include(h => h.Accommodation)
                     .Include(h => h.AccommodationType)
                     .AsQueryable();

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