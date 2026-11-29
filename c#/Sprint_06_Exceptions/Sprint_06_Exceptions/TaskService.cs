using System;
namespace Sprint_06_Exceptions
{
	public class TaskService
	{
        public void AddTask(string idInput, string title)
		{
			int id = int.Parse(idInput);

			if (id <=0)
			{
				throw new ArgumentOutOfRangeException(nameof(id), "Id number must be positive");
			}

			if (string.IsNullOrWhiteSpace(title))
			{
				throw new InvalidTaskException("tasl title can not be empty!");
			}

            Console.WriteLine($"Task #{id} ('{title}') added successfully.");
        }
	}
}

