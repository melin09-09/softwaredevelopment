using System.Threading.Channels;
using Microsoft.VisualBasic.FileIO;

namespace TodoManager2409
{
    internal class Program
    {
        //static TodoService service = new TodoService();

        static void Main(string[] args)
        {
            //TodoService service = new TodoService();
            ////TodoStorage storage = new TodoStorage();
            FileStorage fileStorage = new FileStorage("todos.json");
            TodoService service = new TodoService(fileStorage);

            while (true)
            {
                Console.WriteLine("=== ЗАДАЧИ ===");
                Console.WriteLine("1. Добавяне на задача");
                Console.WriteLine("2. Всички въведени задачи");
                Console.WriteLine("3. Избери задача, която да е изпълнена");
                Console.WriteLine("4. Изтрий задачата");
                Console.WriteLine("5. Изход");
                Console.WriteLine("Изберете опция (1-5): ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        AddTitle(service);
                        break;

                    case "2":
                        ShowTasks(service);
                        break;

                    case "3":
                        CompleteTask(service);
                        break;
                        
                    case "4":
                        DeleteTask(service);
                        break;

                    case "5":
                        Console.WriteLine("Изход");
                        return;

                    default:
                        Console.WriteLine("Невалиден избор. Моля опитайте отново");
                        break;
                }

            }

        }
        
        static void AddTitle(TodoService service)
        {
            Console.Clear();
            Console.WriteLine();
            Console.WriteLine("--- Добавяне на нова задача ---");
            Console.Write("Въведете заглавие: ");
            string title = Console.ReadLine();
            Console.Write("Въведете описание: ");
            string description = Console.ReadLine();
            Console.Write("Въведете краен срок: ");
            DateTime date;
            while(!DateTime.TryParse(Console.ReadLine(), out date))
            {
                Console.WriteLine("Невалидна дата.Въведи отново");
                Console.Write("Краен срок: ");
            }
            service.Add(title, description, date);
            Console.WriteLine("Задачата е добавена!");


        }

        static void ShowTasks(TodoService service)
        {
            Console.Clear();
            Console.WriteLine();
            Console.WriteLine("==== Всички задачи ====");

            var todos = service.GetAll();
            if (todos.Count == 0)
            {
                Console.WriteLine("Няма въведени задачи");
                return;
            }
            else
            {
                foreach (Zadacha todoItem in todos)
                {
                    Console.WriteLine($"{todoItem}");
   
                }
            }
            
        }
        static void CompleteTask(TodoService service)
        {
           
            
            Console.Clear();
            Console.WriteLine("=====  Маркирай задача като завършена =======");
            ShowTasks(service);
            Console.Write("Избери Id: ");
            int id = int.Parse(Console.ReadLine());

            service.Complete(id);
            Console.WriteLine("Задачата е изпълнена");

           
        }
        static void DeleteTask(TodoService service)
        {
            Console.Clear();
            Console.WriteLine();
            Console.WriteLine("=====  Изтрий задача =======\n");
            ShowTasks(service);

            Console.Write("Избери Id: ");
            int id;

            while (!int.TryParse(Console.ReadLine(), out id))
            {
                Console.WriteLine("Невалидно id.");
                Console.Write("Избери Id: ");
            }

            service.Delete(id);

            Console.WriteLine("Задачата е изтрита.");

    

        }
    }
}
