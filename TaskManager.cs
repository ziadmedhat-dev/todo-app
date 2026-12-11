using System;
using System.Collections.Generic;

namespace TodoApp
{
    // This class has the list of tasks and the things we can do with it
    public class TaskManager
    {
        private List<TaskItem> tasks;
        private FileHandler fileHandler;
        private int nextId;

        public TaskManager(FileHandler fileHandler)
        {
            this.fileHandler = fileHandler;
            tasks = fileHandler.LoadTasks();

            // find the biggest id so new tasks get a new number
            nextId = 1;
            foreach (TaskItem task in tasks)
            {
                if (task.Id >= nextId)
                {
                    nextId = task.Id + 1;
                }
            }
        }

        public void AddTask(string title)
        {
            TaskItem task = new TaskItem(nextId, title);
            nextId++;
            tasks.Add(task);
            fileHandler.SaveTasks(tasks);
            Console.WriteLine("Task added.");
        }

        public void ShowTasks()
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("No tasks yet.");
                return;
            }

            foreach (TaskItem task in tasks)
            {
                Console.WriteLine(task);
            }
        }

        public void CompleteTask(int id)
        {
            TaskItem task = FindTask(id);
            if (task == null)
            {
                Console.WriteLine("There is no task with this number.");
                return;
            }

            task.IsDone = true;
            fileHandler.SaveTasks(tasks);
            Console.WriteLine("Task marked as done.");
        }

        public void DeleteTask(int id)
        {
            TaskItem task = FindTask(id);
            if (task == null)
            {
                Console.WriteLine("There is no task with this number.");
                return;
            }

            tasks.Remove(task);
            fileHandler.SaveTasks(tasks);
            Console.WriteLine("Task deleted.");
        }

        // look for a task by id, gives null if not found
        private TaskItem FindTask(int id)
        {
            foreach (TaskItem task in tasks)
            {
                if (task.Id == id)
                {
                    return task;
                }
            }
            return null;
        }
    }
}
