using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PMS.Areas.Dashboard.Controllers
{
    public class AdministrationController : Controller
    {
        // GET: Dashboard/Administration
        public ActionResult Index()
        {
            return View();
        }
    }
}