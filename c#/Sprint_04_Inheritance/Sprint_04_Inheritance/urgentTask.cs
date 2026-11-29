using System;
namespace Sprint_04_Inheritance
{
	public class urgentTask : TaskItem
	{
		public string Deadline { get; set; }

        public urgentTask(int id, string title, string deadline) : base(id,title) 
        {
            Deadline = deadline;
        }

        public override void Print()
        {
            Console.WriteLine($"[URGENT #{Id}] {Title} (Due: {Deadline}) - Done: {IsDone}");
        }

    }
	
}

