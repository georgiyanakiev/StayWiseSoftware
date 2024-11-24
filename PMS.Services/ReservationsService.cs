using PMS.Data;
using PMS.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PMS.Services
{
    public class ReservationsService
    {
        // Fetch all reservations
        public IEnumerable<Reservation> GetAllReservations()
        {
            using (var context = new PMSContext())
            {
                return context.GetReservations().ToList();  // Assuming GetReservations() returns DbSet<Reservation>
            }
        }

        // Fetch all reservations by reservation package ID
        public IEnumerable<Reservation> GetAllReservationsByReservationPackage(int reservationPackageID)
        {
            using (var context = new PMSContext())
            {
                return context.GetReservations()
                    .Where(x => x.ReservationId == reservationPackageID)
                    .ToList();
            }
        }

        public IEnumerable<Reservation> SearchReservations(string searchTerm, int? reservationPackageID, int page, int recordSize)
        {
            using (var context = new PMSContext())
            {
                // Get reservations and ensure it isn't null
                var reservations = context.GetReservations();

                // Apply search filters
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    reservations = reservations.Where(a => a.GuestName != null && a.GuestName.ToLower().Contains(searchTerm.ToLower()));
                }

                if (reservationPackageID.HasValue && reservationPackageID.Value > 0)
                {
                    reservations = reservations.Where(a => a.ReservationId == reservationPackageID.Value);
                }

                var skip = (page - 1) * recordSize;

                return reservations.OrderBy(x => x.ReservationId)
                                   .Skip(skip)
                                   .Take(recordSize)
                                   .ToList();
            }
        }

        public int SearchReservationCount(string searchTerm, int? reservationPackageID)
        {
            using (var context = new PMSContext())
            {
                // Get reservations and ensure it isn't null
                var reservations = context.GetReservations();

                // Apply filters
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    reservations = reservations.Where(a => a.GuestName != null && a.GuestName.ToLower().Contains(searchTerm.ToLower()));
                }

                if (reservationPackageID.HasValue && reservationPackageID.Value > 0)
                {
                    reservations = reservations.Where(a => a.ReservationId == reservationPackageID.Value);
                }

                return reservations.Count();
            }
        }


        // Get a reservation by its ID
        public Reservation GetReservationByID(int ID)
        {
            using (var context = new PMSContext())
            {
                // Use FirstOrDefault instead of Find for IQueryable
                return context.Reservations
                              .FirstOrDefault(r => r.ReservationId == ID); // Find the reservation by its ID
            }
        }

        // Save a reservation
        public bool SaveReservation(Reservation reservation)
        {
            var context = new PMSContext();

            try
            {
                // Ensure the reservation is valid (could add further custom validation here)
                if (reservation == null)
                {
                    Console.WriteLine("Reservation object is null.");
                    return false;
                }

                // Get the DbSet<Reservation> directly
                var reservations = context.Reservations;

                // Add the reservation to the context
                reservations.Add(reservation);

                // Attempt to save changes
                context.SaveChanges();
                return true;
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                // Log validation errors
                foreach (var validationErrors in ex.EntityValidationErrors)
                {
                    foreach (var validationError in validationErrors.ValidationErrors)
                    {
                        Console.WriteLine($"Property: {validationError.PropertyName}, Error: {validationError.ErrorMessage}");
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                // Catch any other exceptions that may occur
                Console.WriteLine($"An error occurred while saving: {ex.Message}");
                return false;
            }
        }


        // Update an existing reservation
        public bool UpdateReservation(Reservation reservation)
        {
            using (var context = new PMSContext())
            {
                context.Entry(reservation).State = System.Data.Entity.EntityState.Modified;

                // Validate before saving
                var validationErrors = context.GetValidationErrors().ToList();
                if (validationErrors.Any())
                {
                    // Log or handle validation errors
                    return false;
                }

                return context.SaveChanges() > 0;
            }
        }

        // Delete a reservation
        public bool DeleteReservation(Reservation reservation)
        {
            using (var context = new PMSContext())
            {
                // Use FirstOrDefault to find the reservation by ReservationId in the DbSet
                var entity = context.Reservations.FirstOrDefault(r => r.ReservationId == reservation.ReservationId);

                if (entity != null)
                {
                    // Remove the found reservation from the DbSet<Reservation>
                    context.Reservations.Remove(entity);

                    // Attempt to save the changes
                    return context.SaveChanges() > 0;
                }

                return false;  // Entity not found
            }
        }


    }
}
