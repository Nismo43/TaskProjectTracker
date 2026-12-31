namespace TaskTracker
{
    class Program
    {
        static void Main(string[] args)
        {
            Directory.CreateDirectory("data");

            LogWriter logger = new LogWriter("data/logs.txt");
            JsonStorage storage = new JsonStorage("data/tasks.json");

            TaskManager manager = new TaskManager(storage, logger);
            Menu menu = new Menu(manager);

            logger.Write("App started");
            menu.Show();
            logger.Write("App closed");
        }
    }
}