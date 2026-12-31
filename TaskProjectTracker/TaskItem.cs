namespace TaskTracker
{
    // A basic task. BaseEntity style inheritance is done via Project below.
    public class TaskItem
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public DateTime DueDate { get; set; }
        public string Priority { get; set; }   // Low / Medium / High
        public string Status { get; set; }     // ToDo / InProgress / Done
        public string Assignee { get; set; }

        public bool IsOverdue()
        {
            return Status != "Done" && DueDate < DateTime.Now;
        }

        public override string ToString()
        {
            return $"[{Id}] {Title} | Due {DueDate:yyyy-MM-dd} | {Priority} | {Status} | {Assignee}";
        }
    }
}