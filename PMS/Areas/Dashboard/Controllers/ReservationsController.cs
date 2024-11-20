using System.Linq;
using System.Net;
using System.Web.Mvc;
using PMS.Data;
using PMS.Entities;

namespace PMS.Areas.Dashboard.Controllers
{
    public class ReservationsController : Controller
    {
        // GET: Dashboard/Reservations
        private PMSContext db = new PMSContext();

        // GET: HotelReservations
        public ActionResult Index()
        {
            var reservations = db.Reservations.ToList();
            return View(reservations);
        }

        // GET: HotelReservations/CreateSystem.Data.Entity.Core.EntityCommandExecutionException: 'An error occurred while executing the command definition. See the inner exception for details.'

        public ActionResult Create()
        {
            return View();
        }

        // POST: HotelReservations/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Reservation reservation)
        {
            if (ModelState.IsValid)
            {
                db.Reservations.Add(reservation); // Add the reservation entity to the database
                db.SaveChanges(); // Commit the changes to the database
                return RedirectToAction("Index"); // Redirect to the Index action after successful save
            }
            return View(reservation); // If invalid, return the view with the current reservation model
        }



        // GET: HotelReservations/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var reservation = db.Reservations.Find(id);
            if (reservation == null)
            {
                return HttpNotFound();
            }

            return View(reservation);
        }

        // GET: HotelReservations/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var reservation = db.Reservations.Find(id);
            if (reservation == null)
            {
                return HttpNotFound();
            }

            return View(reservation);
        }

        // POST: HotelReservations/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ReservationsController reservation)
        {
            if (ModelState.IsValid)
            {
                db.Entry(reservation).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(reservation);
        }

        // GET: HotelReservations/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var reservation = db.Reservations.Find(id);
            if (reservation == null)
            {
                return HttpNotFound();
            }

            return View(reservation);
        }

        // POST: HotelReservations/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var reservation = db.Reservations.Find(id);
            db.Reservations.Remove(reservation);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}