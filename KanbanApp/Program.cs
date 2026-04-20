using System.Data;
using KanbanApp;

var service = new TaskService();

var board = new Kanban_Board();


while (true)
{
    Console.WriteLine("\n===== KANBAN APP =====");
    Console.WriteLine("1. Add Task");
    Console.WriteLine("2. View All Tasks");
    Console.WriteLine("3. Move Task");
    Console.WriteLine("4. Delete Task");
    Console.WriteLine("5. View KanBan Board");
    Console.WriteLine("0. Exit");
    Console.Write("Select: ");

    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.Clear();
            board.ShowBoard(service);

            Console.Write("Title: ");
            var title = Console.ReadLine();
            Console.Write("Description: ");
            var desc = Console.ReadLine();
            service.AddTask(title, desc);
            Console.WriteLine("Task Add Successfully ✔✔✔");
            
            Console.ReadLine();
            Console.Clear();
            board.ShowBoard(service);
            break;

        case "2":
            Console.Clear();
            board.ShowBoard(service);
            //Console.Clear();5
            var tasks = service.GetAll();
            Console.WriteLine("ID      Title                    Desc  ");
            foreach (var t in tasks)
                Console.WriteLine($"{t.Id}. {t.Title}.  {t.Description}.");
            break;

        case "3":
            Console.Clear();
            board.ShowBoard(service);
            Console.Write("Task ID: ");
            int id1 = int.Parse(Console.ReadLine());
            service.MoveTask(id1);
            Console.WriteLine("Task Move Successfully ✔✔✔");
            Console.ReadLine();
            Console.Clear();
            board.ShowBoard(service);
            break;

        case "4":
            Console.Clear();
            board.ShowBoard(service);
            Console.Write("Task ID: ");
            int id2 = int.Parse(Console.ReadLine());
            service.DeleteTask(id2);
            Console.WriteLine("Task Delete Successfully ✔✔✔");
            Console.ReadLine();
            Console.Clear();
            board.ShowBoard(service);
            break;
        case "5":
            Console.Clear();
            board.ShowBoard(service);
            break;



        case "0":
            return;
    }
}