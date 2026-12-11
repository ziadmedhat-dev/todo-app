using System;

namespace TodoApp
{
    class Program
    {
        static void Main(string[] args)
        {
            FileHandler fileHandler = new FileHandler("tasks.json");
            TaskManager manager = new TaskManager(fileHandler);

            bool running = true;
            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine();
                if (choice == null)
                {
                    break; // no more input
                }

                if (choice == "1")
                {
                    Console.Write("Task title: ");
                    string title = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(title))
                    {
                        Console.WriteLine("The title can not be empty.");
                    }
                    else
                    {
                        manager.AddTask(title.Trim());
                    }
                }
                else if (choice == "2")
                {
                    manager.ShowTasks();
                }
                else if (choice == "3")
                {
                    int id = ReadNumber("Task number to complete: ");
                    manager.CompleteTask(id);
                }
                else if (choice == "4")
                {
                    int id = ReadNumber("Task number to delete: ");
                    manager.DeleteTask(id);
                }
                else if (choice == "5")
                {
                    Console.WriteLine("Bye!");
                    running = false;
                }
                else
                {
                    Console.WriteLine("Wrong choice, try again.");
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine();
            Console.WriteLine("=== To-Do App ===");
            Console.WriteLine("1. Add task");
            Console.WriteLine("2. Show tasks");
            Console.WriteLine("3. Complete task");
            Console.WriteLine("4. Delete task");
            Console.WriteLine("5. Exit");
            Console.Write("Your choice: ");
        }

        // asks the user for a number, returns -1 if it is not a number
        static int ReadNumber(string message)
        {
            Console.Write(message);
            string text = Console.ReadLine();
            try
            {
                return int.Parse(text);
            }
            catch (Exception)
            {
                Console.WriteLine("Please write a number.");
                return -1;
            }
        }
    }
}
