using System;
using System.Linq;
using System.Text;
using PMS.Entities;
using System.Data.Entity;
using System.Collections.Generic;
using System.Data.Entity.Core.Metadata.Edm;
using Microsoft.AspNet.Identity.EntityFramework;

namespace PMS.Data
{
    public class PMSContext : IdentityDbContext
    {
        private DbSet<Reservation>  reservations;
        public DbSet<User> User { get; set; }
        public IQueryable<Reservation> GetReservations()
        {
            return Reservations ?? Enumerable.Empty<Reservation>().AsQueryable();
        }

        public void SetReservations(DbSet<Reservation> value)
        {
            reservations = value;
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            Database.SetInitializer<PMSContext>(null);
            modelBuilder.Entity<Accommodation>()
                        .HasOptional(a => a.AccommodationType)
                        .WithMany()
                        .HasForeignKey(a => a.AccommodationTypeID)
                        .WillCascadeOnDelete(false);

            modelBuilder.Entity<Reservation>().ToTable("Reservations");
            modelBuilder.Entity<Housekeeping>().ToTable("Housekeepings");

            base.OnModelCreating(modelBuilder);
        }
      //   public PMSContext() : base("StaywiseConnection")
      //   {
      //   }

        public PMSContext() : base("PMSConnectionString")
        {
        }

        public static PMSContext Create()
        {
            return new PMSContext();
        }

        public DbSet<AccommodationType> AccommodationTypes { get; set; }
        public DbSet<AccommodationPackage> AccommodationPackages { get; set; }
        public DbSet<AccommodationPackagePicture> AccommodationPackagePictures { get; set; }
        public DbSet<Accommodation> Accommodations { get; set; }
        public DbSet<AccommodationPicture> AccommodationPictures { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Picture> Pictures { get; set; }
        public DbSet<ReservationType> ReservationTypes { get; set; }
        public DbSet<ReservationPackage> ReservationPackages { get; set; }
        public DbSet<ReservationPackagePicture> ReservationPackagePictures { get; set; }
        public DbSet<Reservation> Reservations { get; set; }      
        public DbSet<RoomType> RoomTypes { get; set; }
        public RoomStatus RoomStatus { get; set; }
        public DbSet<Package> Packages { get; set; }
        public DbSet<ReservationPicture> ReservationPictures { get; set; }
        public DbSet<Housekeeping> Housekeepings { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Task> Tasks { get; set; }
        public DbSet<DemoRequest> DemoRequests { get; set; }
        public object AvailableRoom { get; set; }
    }

    public class RoomType
    {
        public int ID { get; set; }
        public string RoomTypes { get; set; }
    }

    public class AvailableRoom
    {
        public int ID { get; set; }
        public string AvailableRooms { get; set; }
    }

    public class Package
    {
        public int ID { get; set; }
        public string Name { get; set; }
    }
    public class DemoRequest
    {
        public int ID { get; set; }
        public string RequestDetails { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public DateTime RequestedAt { get; set; }
    }

}
