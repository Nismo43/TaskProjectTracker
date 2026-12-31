namespace TaskTracker
{
    // Factory pattern. Every task is created here so the ID is always set.
    public static class TaskFactory
    {
        public static TaskItem Create(string title, DateTime due, string priority, string assignee)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title cannot be empty.");

            if (string.IsNullOrWhiteSpace(assignee))
                throw new ArgumentException("Assignee cannot be empty.");

            TaskItem t = new TaskItem();
            t.Id = Guid.NewGuid().ToString("N").Substring(0, 6).ToUpper();
            t.Title = title.Trim();
            t.DueDate = due;
            t.Priority = priority;
            t.Status = "ToDo";
            t.Assignee = assignee.Trim();
            return t;
        }
    }
}