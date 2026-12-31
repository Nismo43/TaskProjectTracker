namespace TaskTracker
{
    // Interface so the manager doesn't care how data is saved.
    public interface IStorage
    {
        void Save(List<TaskItem> tasks);
        List<TaskItem> Load();
    }
}