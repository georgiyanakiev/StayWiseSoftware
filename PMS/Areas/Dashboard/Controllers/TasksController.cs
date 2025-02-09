using System;
using PMS.Data;
using System.Web;
using System.Linq;
using PMS.Entities;
using PMS.Services;
using PMS.ViewModels;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using Microsoft.Extensions.Logging;
using System.Net.NetworkInformation;
using PMS.Areas.Dashboard.ViewModels;

namespace PMS.Areas.Dashboard.Controllers
{
    public class TasksController : Controller
    {

        TaskService tasksService = new TaskService();
        
        public ActionResult Index(string searchTerm, int? taskId, int? page)
        {
            int recordSize = 10;
            page = page ?? 1;

            TaskViewModel model = new TaskViewModel();


           // model.Tasks = tasksService.GetAllTask(); // Corrected method name
            model.SearchTerm = searchTerm;

            model.Tasks = tasksService.SearchTask(searchTerm, taskId, page.Value, recordSize);
            var totalRecords = tasksService.SearchTaskCount(searchTerm, taskId);

            model.Pager = new Pager(totalRecords, page, recordSize);

            // Create a new ReportsViewModels instance to pass tasks
            var reportsModel = new ReportsViewModels
            {
                Tasks = model.Tasks // Assign tasks to the ReportsViewModels
            };

            return View(model);
        }

        [HttpGet]
        public ActionResult Action(int? ID)
        {
            TaskActionModel model = new TaskActionModel();

            if (ID.HasValue)
            {
                var task = tasksService.GetAllTaskByTaskID(ID.Value).FirstOrDefault();

                if (task != null)
                {
                    model.ID = task.ID;
                    model.TaskName = task.TaskName;
                    model.TaskNumber = task.TaskNumber;
                    model.Priority = task.Priority;
                    model.Status = task.Status;
                    model.Deadline = task.Deadline;
                    model.Assignee = task.Assignee;
                }
            }

            return PartialView("_Action", model);
        }

        [HttpPost]
        public JsonResult Action(TaskActionModel model)
        {
            JsonResult json = new JsonResult();

            var result = false;

            if (model.ID > 0)
            {
                var tasks = tasksService.GetTaskByID(model.ID);

                tasks.ID = model.ID;
                tasks.TaskName = model.TaskName;
                tasks.TaskNumber = model.TaskNumber;
                tasks.Priority = model.Priority;
                tasks.Status = model.Status;
                tasks.Deadline = model.Deadline;
                tasks.Assignee = model.Assignee;              

                result = tasksService.UpdateTask(tasks);
            }
            else
            {
                Task tasks = new Task();

                tasks.ID = model.ID;
                tasks.TaskName = model.TaskName;
                tasks.TaskNumber = model.TaskNumber;
                tasks.Priority = model.Priority;
                tasks.Status = model.Status;
                tasks.Deadline = model.Deadline;
                tasks.Assignee = model.Assignee;

                result = tasksService.SaveTask(tasks);
            }

            if (result)
            {
                json.Data = new { Success = true };
            }
            else
            {
                json.Data = new { Success = false, Message = "Unable to perform action on Reservations." };
            }

            return json;
        }



        [HttpGet]
        public ActionResult Delete(int ID)
        {
            var tasks = tasksService.GetTaskByID(ID);
            if (tasks == null)
            {
                return HttpNotFound("Task not found.");
            }

            var model = new TaskActionModel { ID = tasks.ID };
            return PartialView("_Delete", model);
        }

        [HttpPost]
        public JsonResult Delete(TaskActionModel model)
        {
            if (model.ID <= 0)
            {
                return Json(new { Success = false, Message = "Invalid ID provided." });
            }

            try
            {
                var tasks = tasksService.GetTaskByID(model.ID);
                if (tasks == null) throw new Exception("Tasks not found.");

                var result = tasksService.DeleteTask(tasks);
                return Json(new { Success = result });
            }
            catch (Exception ex)
            {
                // Log the error
                Console.WriteLine($"Error in Delete method: {ex.Message}");
                return Json(new { Success = false, Message = "An error occurred while deleting task." });
            }
        }

        public ActionResult CheckOut(int id)
        {
            using (var context = new PMSContext())
            {
                var tasks = context.Tasks.FirstOrDefault(r => r.ID == id);
                if (tasks == null)
                {
                    return HttpNotFound("Task not found.");
                }

                tasks.TaskName = "Completed";
                tasks.TaskNumber = "Completed";

                context.SaveChanges();

                TempData["SuccessMessage"] = $"{tasks.TaskName} has been completed successfully.";
                return RedirectToAction("Index");
            }
        }

        public ActionResult PrintInvoice(int id)
        {
            using (var context = new PMSContext())
            {
                var tasks = context.Tasks
                .FirstOrDefault(r => r.ID == id);

                if (tasks == null)
                {
                    return HttpNotFound("Tasks not found.");
                }

                return View(tasks);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LogOff()
        {
            HttpContext.GetOwinContext().Authentication.SignOut(DefaultAuthenticationTypes.ApplicationCookie);
            return RedirectToAction("Index", "Home", new { area = "" });
        }
    }
}
