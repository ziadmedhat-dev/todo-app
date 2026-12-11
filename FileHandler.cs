using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace TodoApp
{
    // This class only saves and loads the tasks from a JSON file
    public class FileHandler
    {
        private string filePath;

        public FileHandler(string filePath)
        {
            this.filePath = filePath;
        }

        // save the list of tasks to the file
        public void SaveTasks(List<TaskItem> tasks)
        {
            try
            {
                JsonSerializerOptions options = new JsonSerializerOptions();
                options.WriteIndented = true; // makes the file easy to read
                string json = JsonSerializer.Serialize(tasks, options);
                File.WriteAllText(filePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Could not save the tasks: " + ex.Message);
            }
        }

        // load the list of tasks from the file
        public List<TaskItem> LoadTasks()
        {
            List<TaskItem> tasks = new List<TaskItem>();

            // if the file is not there yet, just start with an empty list
            if (!File.Exists(filePath))
            {
                return tasks;
            }

            try
            {
                string json = File.ReadAllText(filePath);
                List<TaskItem> loaded = JsonSerializer.Deserialize<List<TaskItem>>(json);
                if (loaded != null)
                {
                    tasks = loaded;
                }
            }
            catch (JsonException)
            {
                Console.WriteLine("The tasks file is broken, starting with an empty list.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Could not load the tasks: " + ex.Message);
            }

            return tasks;
        }
    }
}
