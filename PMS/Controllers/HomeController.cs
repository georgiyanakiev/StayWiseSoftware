using PMS.Areas.Dashboard.ViewModels;
using PMS.Entities;
using PMS.Services;
using PMS.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PMS.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            ReservationViewModels model = new ReservationViewModels();

            AccommodationTypesService service = new AccommodationTypesService();
            AccommodationPackagesService accommodationPackagesService = new AccommodationPackagesService();
       
            
            return View(model);
        }

        public ActionResult KnowMore()
        {
           
            return View();
        }

        public ActionResult ViewDetail()
        {

            return View();
        }
    }
}