namespace TaskTracker
{
    // All console menus live here.
    public class Menu
    {
        private TaskManager manager;

        public Menu(TaskManager manager)
        {
            this.manager = manager;
        }

        public void Show()
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("---- TASK TRACKER ----");
                Console.WriteLine("1. Add task");
                Console.WriteLine("2. View all tasks");
                Console.WriteLine("3. Update task status");
                Console.WriteLine("4. Delete task");
                Console.WriteLine("5. Search by ID");
                Console.WriteLine("6. Search by title");
                Console.WriteLine("7. Sort by priority");
                Console.WriteLine("8. Sort by due date");
                Console.WriteLine("9. Overdue report");
                Console.WriteLine("10. Upcoming report");
                Console.WriteLine("0. Exit");
                Console.Write("Choose: ");

                string choice = Console.ReadLine();

                try
                {
                    if (choice == "1") AddTask();
                    else if (choice == "2") ViewAll();
                    else if (choice == "3") UpdateStatus();
                    else if (choice == "4") DeleteTask();
                    else if (choice == "5") SearchById();
                    else if (choice == "6") SearchByTitle();
                    else if (choice == "7") ShowByPriority();
                    else if (choice == "8") ShowByDueDate();
                    else if (choice == "9") OverdueReport();
                    else if (choice == "10") UpcomingReport();
                    else if (choice == "0") running = false;
                    else Console.WriteLine("That is not a valid option.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Something went wrong: " + ex.Message);
                }
            }
        }

        private void AddTask()
        {
            Console.Write("Title: ");
            string title = Console.ReadLine();

            DateTime due = Helpers.ReadDate("Due date (yyyy-MM-dd): ");
            string priority = Helpers.ReadPriority();

            Console.Write("Assignee: ");
            string assignee = Console.ReadLine();

            TaskItem t = manager.AddTask(title, due, priority, assignee);
            Console.WriteLine("Task added: " + t);
        }

        private void ViewAll()
        {
            List<TaskItem> list = manager.GetAll();

            if (list.Count == 0)
            {
                Console.WriteLine("No tasks yet.");
                return;
            }

            for (int i = 0; i < list.Count; i++)
            {
                Console.WriteLine(list[i]);
            }
        }

        private void UpdateStatus()
        {
            Console.Write("Task ID: ");
            string id = Console.ReadLine();

            string status = Helpers.ReadStatus();

            if (manager.UpdateStatus(id, status))
                Console.WriteLine("Status updated.");
            else
                Console.WriteLine("Task not found.");
        }

        private void DeleteTask()
        {
            Console.Write("Task ID: ");
            string id = Console.ReadLine();

            if (manager.DeleteTask(id))
                Console.WriteLine("Task deleted.");
            else
                Console.WriteLine("Task not found.");
        }

        private void SearchById()
        {
            Console.Write("Task ID: ");
            string id = Console.ReadLine();

            TaskItem t = manager.FindById(id);

            if (t == null)
                Console.WriteLine("No task with that ID.");
            else
                Console.WriteLine(t);
        }

        private void SearchByTitle()
        {
            Console.Write("Title contains: ");
            string text = Console.ReadLine();

            List<TaskItem> results = manager.SearchByTitle(text);

            if (results.Count == 0)
            {
                Console.WriteLine("No matches.");
                return;
            }

            for (int i = 0; i < results.Count; i++)
            {
                Console.WriteLine(results[i]);
            }
        }

        private void ShowByPriority()
        {
            List<TaskItem> sorted = manager.SortByPriority();

            for (int i = 0; i < sorted.Count; i++)
            {
                Console.WriteLine(sorted[i]);
            }
        }

        private void ShowByDueDate()
        {
            List<TaskItem> sorted = manager.SortByDueDate();

            for (int i = 0; i < sorted.Count; i++)
            {
                Console.WriteLine(sorted[i]);
            }
        }

        private void OverdueReport()
        {
            List<TaskItem> overdue = manager.GetOverdue();

            string path = "data/overdue_report.txt";
            Directory.CreateDirectory("data");

            using (StreamWriter writer = new StreamWriter(path))
            {
                writer.WriteLine("OVERDUE TASKS");
                writer.WriteLine("Generated: " + DateTime.Now);
                writer.WriteLine("Count: " + overdue.Count);
                writer.WriteLine();

                if (overdue.Count == 0)
                {
                    writer.WriteLine("Nothing overdue.");
                }
                else
                {
                    for (int i = 0; i < overdue.Count; i++)
                    {
                        writer.WriteLine(overdue[i]);
                    }
                }
            }

            Console.WriteLine("Report saved to " + path);
        }

        private void UpcomingReport()
        {
            List<TaskItem> upcoming = manager.GetUpcoming(7);

            string path = "data/upcoming_report.txt";
            Directory.CreateDirectory("data");

            using (StreamWriter writer = new StreamWriter(path))
            {
                writer.WriteLine("TASKS DUE IN NEXT 7 DAYS");
                writer.WriteLine("Generated: " + DateTime.Now);
                writer.WriteLine("Count: " + upcoming.Count);
                writer.WriteLine();

                if (upcoming.Count == 0)
                {
                    writer.WriteLine("Nothing coming up.");
                }
                else
                {
                    for (int i = 0; i < upcoming.Count; i++)
                    {
                        writer.WriteLine(upcoming[i]);
                    }
                }
            }

            Console.WriteLine("Report saved to " + path);
        }
    }
}