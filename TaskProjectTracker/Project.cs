namespace TaskTracker
{
    // Small inheritance demo: Project is a "thing with an id and a name".
    // TaskItem could inherit from this too, but keeping them separate is simpler.
    public class Project
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public override string ToString()
        {
            return $"[{Id}] {Name}";
        }
    }
}