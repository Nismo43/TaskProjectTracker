namespace TaskTracker
{
    // Main business logic. Talks to IStorage and LogWriter.
    public class TaskManager
    {
        private IStorage storage;
        private LogWriter logger;
        private List<TaskItem> tasks;

        public TaskManager(IStorage storage, LogWriter logger)
        {
            this.storage = storage;
            this.logger = logger;
            this.tasks = storage.Load();
        }

        public List<TaskItem> GetAll()
        {
            return tasks;
        }

        public TaskItem AddTask(string title, DateTime due, string priority, string assignee)
        {
            TaskItem t = TaskFactory.Create(title, due, priority, assignee);
            tasks.Add(t);
            storage.Save(tasks);
            logger.Write("Task created: " + t.Id + " " + t.Title);
            return t;
        }

        public bool UpdateStatus(string id, string newStatus)
        {
            TaskItem t = FindById(id);
            if (t == null)
            {
                logger.Write("Update status failed, id not found: " + id);
                return false;
            }

            t.Status = newStatus;
            storage.Save(tasks);
            logger.Write("Task " + id + " status changed to " + newStatus);
            return true;
        }

        public bool DeleteTask(string id)
        {
            TaskItem t = FindById(id);
            if (t == null) return false;

            tasks.Remove(t);
            storage.Save(tasks);
            logger.Write("Task deleted: " + id);
            return true;
        }

        // Simple linear search.
        public TaskItem FindById(string id)
        {
            for (int i = 0; i < tasks.Count; i++)
            {
                if (tasks[i].Id.ToUpper() == id.ToUpper())
                {
                    return tasks[i];
                }
            }
            return null;
        }

        // Linear search by title (contains).
        public List<TaskItem> SearchByTitle(string text)
        {
            List<TaskItem> results = new List<TaskItem>();
            for (int i = 0; i < tasks.Count; i++)
            {
                if (tasks[i].Title.ToLower().Contains(text.ToLower()))
                {
                    results.Add(tasks[i]);
                }
            }
            return results;
        }

        // Bubble sort by priority (High first). Done manually on purpose.
        public List<TaskItem> SortByPriority()
        {
            List<TaskItem> copy = new List<TaskItem>(tasks);

            for (int i = 0; i < copy.Count - 1; i++)
            {
                for (int j = 0; j < copy.Count - i - 1; j++)
                {
                    if (PriorityValue(copy[j].Priority) < PriorityValue(copy[j + 1].Priority))
                    {
                        TaskItem temp = copy[j];
                        copy[j] = copy[j + 1];
                        copy[j + 1] = temp;
                    }
                }
            }
            return copy;
        }

        // Sort by due date using the built-in List.Sort for comparison.
        public List<TaskItem> SortByDueDate()
        {
            List<TaskItem> copy = new List<TaskItem>(tasks);
            copy.Sort((a, b) => a.DueDate.CompareTo(b.DueDate));
            return copy;
        }

        public List<TaskItem> GetOverdue()
        {
            List<TaskItem> result = new List<TaskItem>();
            for (int i = 0; i < tasks.Count; i++)
            {
                if (tasks[i].IsOverdue())
                {
                    result.Add(tasks[i]);
                }
            }
            return result;
        }

        public List<TaskItem> GetUpcoming(int days)
        {
            List<TaskItem> result = new List<TaskItem>();
            DateTime limit = DateTime.Now.AddDays(days);
            for (int i = 0; i < tasks.Count; i++)
            {
                TaskItem t = tasks[i];
                if (t.Status != "Done" && t.DueDate >= DateTime.Now && t.DueDate <= limit)
                {
                    result.Add(t);
                }
            }
            return result;
        }

        private int PriorityValue(string p)
        {
            if (p == "High") return 3;
            if (p == "Medium") return 2;
            return 1;
        }
    }
}