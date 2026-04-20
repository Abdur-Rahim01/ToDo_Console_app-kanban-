using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace KanbanApp
{
    public class TaskService
    {
        AppDbContext db = new AppDbContext();
        TaskItem task = new TaskItem();


// View kanban Board................
        public List<TaskItem> GetTasks(string status)
        {
            return db.Tasks
            .Where(t => t.Status == status)
            .ToList();
        }



        // Add Task..................
        public void AddTask(string title, string description)
        {
            var task = new TaskItem
            {
                Title = title,
                Description = description,
                Status = "Todo",

            };

            db.Tasks.Add(task);
            db.SaveChanges();
        }



        //view all task
        public List<TaskItem> GetAll()
        {
            return db.Tasks.ToList();
        }

        //move task
        public void MoveTask(int id)
        {
            var task = db.Tasks.Find(id);

            if (task == null) return;

            if (task.Status == "Todo") task.Status = "Doing";
            else if (task.Status == "Doing") task.Status = "Done";

            db.SaveChanges();
        }


        //Delete Task 
        public void DeleteTask(int id)
        {
            var task = db.Tasks.Find(id);
            if (task != null)
            {
                db.Tasks.Remove(task);
                db.SaveChanges();
            }
        }
    }
}
