using System.Text.Json;

namespace TaskTracker
{
    // Saves and loads the task list as JSON.
    public class JsonStorage : IStorage
    {
        private string filePath;

        public JsonStorage(string path)
        {
            filePath = path;
        }

        public void Save(List<TaskItem> tasks)
        {
            try
            {
                string json = JsonSerializer.Serialize(tasks, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(filePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Could not save tasks: " + ex.Message);
            }
        }

        public List<TaskItem> Load()
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    return new List<TaskItem>();
                }

                string json = File.ReadAllText(filePath);
                if (string.IsNullOrWhiteSpace(json))
                {
                    return new List<TaskItem>();
                }

                List<TaskItem> tasks = JsonSerializer.Deserialize<List<TaskItem>>(json);
                return tasks ?? new List<TaskItem>();
            }
            catch (JsonException)
            {
                Console.WriteLine("tasks.json is broken, starting with empty list.");
                return new List<TaskItem>();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Could not load tasks: " + ex.Message);
                return new List<TaskItem>();
            }
        }
    }
}