using System;

namespace Sprint_08_FileIO
{
    public class TaskItem
    {
        // Public get/set properties are required for JsonSerializer.Deserialize to populate values
        public int Id { get; set; }
        public string Title { get; set; }
        public bool IsDone { get; set; }

        // Parameterless constructor helps JSON deserialization cleanly instantiate objects
        public TaskItem() { }

        public TaskItem(int id, string title, bool isDone = false)
        {
            Id = id;
            Title = title;
            IsDone = isDone;
        }
    }
}