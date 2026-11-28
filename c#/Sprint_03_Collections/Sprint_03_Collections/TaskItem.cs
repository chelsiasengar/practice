using System;
namespace Sprint_03_Collections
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

		public void MarkComplete()
		{
			IsDone = true;
		}

		public void Print()
		{
			Console.WriteLine($"[{Id}] {Title} - Done: {IsDone}");
		}
	}
}

