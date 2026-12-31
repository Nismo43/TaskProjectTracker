namespace TaskTracker
{
    // Writes simple log lines to a text file.
    public class LogWriter
    {
        private string filePath;

        public LogWriter(string path)
        {
            filePath = path;
            string folder = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(folder))
            {
                Directory.CreateDirectory(folder);
            }
        }

        public void Write(string message)
        {
            try
            {
                string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " - " + message;
                File.AppendAllText(filePath, line + Environment.NewLine);
            }
            catch (Exception ex)
            {
                // Logging should never crash the program.
                Console.WriteLine("Log failed: " + ex.Message);
            }
        }
    }
}