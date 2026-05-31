using System;
using System.Collections.Generic;

namespace TODO
{
    class Program
    {
        static List<TodoTask> tasks = new List<TodoTask>();

        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.Title("ToDo App");
                Console.WriteLine("=== TO DO APP ===");
                Console.WriteLine("1. Add Task");
                Console.WriteLine("2. Show Tasks");
                Console.WriteLine("3. Exit");

                Console.Write("Choose: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddTask();
                        break;

                    case "2":
                        ShowTasks();
                        break;

                    case "3":
                        return;

                    default:
                        Console.WriteLine("Invalid Choice");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void AddTask()
        {
            Console.Clear();

            Console.Write("Enter Task Title: ");

            string title = Console.ReadLine();

            TodoTask task = new TodoTask();

            task.Title = title;
            task.IsCompleted = false;

            tasks.Add(task);

            Console.WriteLine("Task Added Successfully");

            Console.ReadKey();
        }

        static void ShowTasks()
        {
            Console.Clear();

            if (tasks.Count == 0)
            {
                Console.WriteLine("No Tasks Found");
            }
            else
            {
                foreach (var task in tasks)
                {
                    Console.WriteLine(task.Title);
                }
            }

            Console.ReadKey();
        }
    }
}