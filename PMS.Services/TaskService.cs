using Microsoft.Extensions.Logging;
using PMS.Data;
using PMS.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;

namespace PMS.Services
{
    public class TaskService
    {
        public List<Task> GetAllTask()
        {
            using (var context = new PMSContext())
            {
                return context.Tasks.ToList(); // Retrieve Task, From should be DateTime
            }
        }

        public IEnumerable<Task> GetAllTaskByTaskID(int taskId)
        {
            var context = new PMSContext();

            return context.Tasks.Where(x => x.ID == taskId).ToList();
        }

        public IEnumerable<Task> SearchTask(string searchTerm, int? taskId, int page, int recordSize)
        {
            var context = new PMSContext();

            var task = context.Tasks.AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                task = task.Where(a => a.TaskNumber.ToLower().Contains(searchTerm.ToLower()));
            }

            if (taskId.HasValue && taskId.Value > 0)
            {
                task = task.Where(a => a.ID == taskId.Value);
            }

            var skip = (page - 1) * recordSize;

            return task.OrderBy(x => x.TaskName).Skip(skip).Take(recordSize).ToList();
        }

        public int SearchTaskCount(string searchTerm, int? taskId)
        {
            var context = new PMSContext();

            var task = context.Tasks.AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                task = task.Where(a => a.TaskName.ToLower().Contains(searchTerm.ToLower()));
            }

            if (taskId.HasValue && taskId.Value > 0)
            {
                task = task.Where(a => a.ID == taskId.Value);
            }

            return task.Count();
        }

        public Task GetTaskByID(int ID)
        {
            using (var context = new PMSContext())
            {
                return context.Tasks.Find(ID);
            }
        }

        public static List<Task> GetAllTask(string searchTerm = null)
        {
            using (var context = new PMSContext())
            {
                var query = context.Tasks.AsQueryable();

                if (!string.IsNullOrEmpty(searchTerm))
                {
                    query = query.Where(h => h.TaskName.Contains(searchTerm) || h.TaskNumber.Contains(searchTerm));
                }

                return query.ToList() ?? new List<Task>(); // Return an empty list if null
            }
        }

        public bool SaveTask(Task tasks)
        {
            var context = new PMSContext();
            
            context.Tasks.Add(tasks);

            return context.SaveChanges() > 0;
        }

        public bool UpdateTask(Task tasks)
        {
            var context = new PMSContext();

            context.Entry(tasks).State = System.Data.Entity.EntityState.Modified;

            return context.SaveChanges() > 0;
        }

        public bool DeleteTask(Task tasks)
        {
            var context = new PMSContext();

            context.Entry(tasks).State = System.Data.Entity.EntityState.Deleted;

            return context.SaveChanges() > 0;
        }      
       
    }
}