using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KanbanApp
{
    public class Kanban_Board
    {
        public void ShowBoard(TaskService taskService)
        {
            var todo = taskService.GetTasks("Todo");
            var doing = taskService.GetTasks("Doing");
            var done = taskService.GetTasks("Done");

            Console.WriteLine("\n\t ========================================= KANBAN BOARD ===========================================\n");
            Console.WriteLine("\t| TODO                           | DOING                          | DONE                           |");
            Console.WriteLine("\t----------------------------------------------------------------------------------------------------");

            int maxRows = Math.Max(todo.Count, Math.Max(doing.Count, done.Count));

            for (int i = 0; i < maxRows; i++)
            {
                string t = i < todo.Count ? $"{todo[i].Id}. {todo[i].Title}" : "";
                string d = i < doing.Count ? $"{doing[i].Id}. {doing[i].Title}" : "";
                string dn = i < done.Count ? $"{done[i].Id}. {done[i].Title}" : "";

                //string t = i < todo.Count ? todo[i].Title : "";
                //string d = i < doing.Count ? doing[i].Title : "";
                //string dn = i < done.Count ? done[i].Title : "";

                Console.WriteLine($"\t| {t,-30} | {d,-30} | {dn,-30} |");
            }

            Console.WriteLine("\t----------------------------------------------------------------------------------------------------\n");
        }
    }
}
