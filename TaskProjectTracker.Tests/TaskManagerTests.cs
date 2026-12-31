using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection.Metadata;
using TaskTracker;
using Xunit;

namespace TaskTracker.Tests
{
    public class TaskManagerTests
    {
        private class MemoryStorage : IStorage
        {
            public List<TaskItem> Items = new List<TaskItem>();
            public void Save(List<TaskItem> tasks) { Items = new List<TaskItem>(tasks); }
            public List<TaskItem> Load() { return Items; }
        }

        private TaskManager MakeManager()
        {
            string logPath = Path.Combine(Path.GetTempPath(), "test_log_" + Guid.NewGuid().ToString("N") + ".txt");
            return new TaskManager(new MemoryStorage(), new LogWriter(logPath));
        }

        [Fact]
        public void AddTask_ShouldIncreaseCount()
        {
            TaskManager m = MakeManager();
            m.AddTask("Finish assignment", DateTime.Now.AddDays(3), "High", "Alex");
            Assert.Single(m.GetAll());
        }

        [Fact]
        public void AddTask_EmptyTitle_ShouldThrow()
        {
            TaskManager m = MakeManager();
            Assert.Throws<ArgumentException>(() =>
                m.AddTask("", DateTime.Now, "Low", "Alex"));
        }

        [Fact]
        public void FindById_ShouldReturnCorrectTask()
        {
            TaskManager m = MakeManager();
            TaskItem t = m.AddTask("Test me", DateTime.Now.AddDays(1), "Medium", "Sam");
            TaskItem found = m.FindById(t.Id);
            Assert.NotNull(found);
            Assert.Equal("Test me", found.Title);
        }

        [Fact]
        public void UpdateStatus_ShouldChangeStatus()
        {
            TaskManager m = MakeManager();
            TaskItem t = m.AddTask("Change me", DateTime.Now, "Low", "Alex");
            bool ok = m.UpdateStatus(t.Id, "Done");
            Assert.True(ok);
            Assert.Equal("Done", m.FindById(t.Id).Status);
        }

        [Fact]
        public void SortByPriority_HighShouldComeFirst()
        {
            TaskManager m = MakeManager();
            m.AddTask("Low one", DateTime.Now, "Low", "Alex");
            m.AddTask("High one", DateTime.Now, "High", "Alex");
            m.AddTask("Medium one", DateTime.Now, "Medium", "Alex");

            List<TaskItem> sorted = m.SortByPriority();
            Assert.Equal("High", sorted[0].Priority);
            Assert.Equal("Medium", sorted[1].Priority);
            Assert.Equal("Low", sorted[2].Priority);
        }

        [Fact]
        public void SortByDueDate_ShouldReturnEarliestFirst()
        {
            TaskManager m = MakeManager();
            DateTime now = DateTime.Now;
            m.AddTask("Later", now.AddDays(5), "Low", "Alex");
            m.AddTask("Earlier", now.AddDays(1), "Low", "Alex");
            m.AddTask("Middle", now.AddDays(3), "Low", "Alex");

            List<TaskItem> sorted = m.SortByDueDate();
            Assert.True(sorted[0].DueDate < sorted[1].DueDate);
            Assert.True(sorted[1].DueDate < sorted[2].DueDate);
        }
    }
}