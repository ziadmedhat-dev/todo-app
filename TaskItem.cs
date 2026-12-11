namespace TodoApp
{
    // This class is one task in the to-do list
    public class TaskItem
    {
        // properties (public get and set so JSON can save and load them)
        public int Id { get; set; }
        public string Title { get; set; }
        public bool IsDone { get; set; }

        // empty constructor, JSON needs it when it loads the file
        public TaskItem()
        {
        }

        // constructor to make a new task
        public TaskItem(int id, string title)
        {
            Id = id;
            Title = title;
            IsDone = false;
        }

        // makes the task into text so we can print it
        public override string ToString()
        {
            string mark = " ";
            if (IsDone)
            {
                mark = "x";
            }
            return Id + ". [" + mark + "] " + Title;
        }
    }
}
