using System;
namespace Sprint_02_Properties
{
	public class TaskItem
	{
		private string _title;

		public int Id { get; private set; }
		public bool IsDone { get; private set; }

		public string Title {
			get { return _title; }
			set
			{
				if (string.IsNullOrWhiteSpace(value))
				{
					Console.WriteLine("warning title can not be empty. keep previous title.");
					return;

				}
				_title = value;
			}

		}

		public TaskItem(int id, string title)
		{
			Id = id;
			_title = "untitled";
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

