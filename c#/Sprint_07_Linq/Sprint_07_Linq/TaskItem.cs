using System;

namespace Sprint_07_Linq
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int Priority { get; set; } // 1 (High) to 3 (Low)
        public bool IsDone { get; set; }

        public TaskItem(int id, string title, int priority, bool isDone)
        {
            Id = id;
            Title = title;
            Priority = priority;
            IsDone = isDone;
        }
    }
}