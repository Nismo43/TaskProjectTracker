namespace TaskTracker
{
    // Small input helpers so Menu.cs doesn't get messy.
    public static class Helpers
    {
        public static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (DateTime.TryParse(input, out DateTime d))
                {
                    return d;
                }
                Console.WriteLine("Not a valid date. Try again (e.g. 2025-12-31).");
            }
        }

        public static string ReadPriority()
        {
            while (true)
            {
                Console.Write("Priority (Low/Medium/High): ");
                string input = Console.ReadLine();

                if (input != null)
                {
                    string p = input.Trim().ToLower();
                    if (p == "low") return "Low";
                    if (p == "medium") return "Medium";
                    if (p == "high") return "High";
                }
                Console.WriteLine("Please type Low, Medium or High.");
            }
        }

        public static string ReadStatus()
        {
            while (true)
            {
                Console.Write("Status (ToDo/InProgress/Done): ");
                string input = Console.ReadLine();

                if (input != null)
                {
                    string s = input.Trim().ToLower();
                    if (s == "todo") return "ToDo";
                    if (s == "inprogress") return "InProgress";
                    if (s == "done") return "Done";
                }
                Console.WriteLine("Please type ToDo, InProgress or Done.");
            }
        }
    }
}