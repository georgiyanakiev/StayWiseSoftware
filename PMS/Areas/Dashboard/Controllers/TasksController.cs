using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PMS.Areas.Dashboard.Controllers
{
    public class TasksController : Controller
    {
        // GET: Dashboard/Tasks
        public ActionResult Index()
        {
            return View();
        }
    }
}