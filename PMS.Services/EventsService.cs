using Microsoft.Extensions.Logging;
using PMS.Data;
using PMS.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;

namespace PMS.Services
{
    public class EventsService
    {
        public List<Event> GetEvents()
        {
            using (var context = new PMSContext())
            {
                return context.Set<Event>().ToList(); // Use Set<Events>() to access the Events DbSet
            }
        }

        public IEnumerable<Event> GetAllEventsByEventsID(int eventId)
        {
            var context = new PMSContext();

            return context.Set<Event>().Where(x => x.ID == eventId).ToList(); // Use Set<Events>() to access the Events DbSet
        }

        public IEnumerable<Event> SearchEvents(string searchTerm, int? eventId, int page, int recordSize)
        {
            var context = new PMSContext();

            var events = context.Set<Event>().AsQueryable(); // Use Set<Events>() to access the Events DbSet

            if (!string.IsNullOrEmpty(searchTerm))
            {
                events = events.Where(a => a.EventNumber.ToLower().Contains(searchTerm.ToLower()));
            }

            if (eventId.HasValue && eventId.Value > 0)
            {
                events = events.Where(a => a.ID == eventId.Value);
            }

            var skip = (page - 1) * recordSize;

            return events.OrderBy(x => x.EventName).Skip(skip).Take(recordSize).ToList();
        }

        public int SearchEventsCount(string searchTerm, int? eventId)
        {
            var context = new PMSContext();

            var events = context.Set<Event>().AsQueryable(); // Use Set<Events>() to access the Events DbSet

            if (!string.IsNullOrEmpty(searchTerm))
            {
                events = events.Where(a => a.EventName.ToLower().Contains(searchTerm.ToLower()));
            }

            if (eventId.HasValue && eventId.Value > 0)
            {
                events = events.Where(a => a.ID == eventId.Value);
            }

            return events.Count();
        }

        public Event GetEventsByID(int ID)
        {
            using (var context = new PMSContext())
            {
                return context.Set<Event>().Find(ID); // Use Set<Events>() to access the Events DbSet
            }
        }

        public static List<Event> GetAllEvents(string searchTerm = null)
        {
            using (var context = new PMSContext())
            {
                var query = context.Set<Event>().AsQueryable(); // Use Set<Events>() to access the Events DbSet

                if (!string.IsNullOrEmpty(searchTerm))
                {
                    query = query.Where(h => h.EventName.Contains(searchTerm) || h.EventNumber.Contains(searchTerm));
                }

                return query.ToList() ?? new List<Event>(); // Return an empty list if null
            }
        }

        public bool SaveEvents(Event events)
        {
            var context = new PMSContext();

            context.Set<Event>().Add(events); // Use Set<Events>() to access the Events DbSet

            return context.SaveChanges() > 0;
        }

        public bool UpdateEvents(Event events)
        {
            var context = new PMSContext();

            context.Entry(events).State = System.Data.Entity.EntityState.Modified;

            return context.SaveChanges() > 0;
        }

        public bool DeleteEvents(Event events)
        {
            var context = new PMSContext();

            context.Entry(events).State = System.Data.Entity.EntityState.Deleted;

            return context.SaveChanges() > 0;
        }

    }
}