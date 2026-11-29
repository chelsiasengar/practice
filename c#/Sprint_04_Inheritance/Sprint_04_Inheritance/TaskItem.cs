using System;
namespace Sprint_04_Inheritance
{
	public class TaskItem
	{
		public int Id { get; private set; }
		public string Title { get; set; }
		public bool IsDone { get; private set; }

		public TaskItem(int id, string title)
		{
			Id = id;
			Title = title;
			IsDone = false;

		}

		public void MarkComplete ()
		{
			IsDone = true;

		}

		public virtual void Print()
		{
			Console.WriteLine($"[Task #{Id}] {Title} - Done: {IsDone}");
		}
	}
}

