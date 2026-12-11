# To-Do App

A small console to-do app written in C#. You can add tasks, show them, mark them as done and delete them. The tasks are saved in a JSON file (tasks.json), so they are still there when you run the app again.

## Files

- Program.cs - the menu and the main loop
- TaskItem.cs - the class for one task (id, title, done or not)
- TaskManager.cs - the list of tasks: add, show, complete, delete
- FileHandler.cs - saves and loads the tasks as JSON (with try/catch)
- TodoApp.csproj - the project file

## How to run

1. Install the .NET 8 SDK.
2. Open a terminal in the project folder.
3. Run: dotnet run
4. Type the number of the option you want (1 to 5) and press Enter.

## Notes

- If tasks.json does not exist, the app starts with an empty list and creates the file when you add a task.
- If the file is broken or can not be read, the app shows a message and does not crash.
