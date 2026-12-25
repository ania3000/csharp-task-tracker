namespace TaskTracker;

internal static class Program
{
    private static readonly TaskStore Store = new();

    private static int Main(string[] args)
    {
        if (args.Length == 0 || args[0] is "help" or "--help" or "-h")
        {
            PrintUsage();
            return 0;
        }

        var tasks = Store.Load();

        switch (args[0].ToLowerInvariant())
        {
            case "add":
                return AddTask(tasks, args);
            case "list":
                return ListTasks(tasks);
            case "complete":
                return SetTaskCompleted(tasks, args, completed: true);
            case "delete":
                return DeleteTask(tasks, args);
            default:
                Console.Error.WriteLine($"Unknown command: {args[0]}");
                PrintUsage();
                return 1;
        }
    }

    private static int AddTask(List<TaskItem> tasks, string[] args)
    {
        var title = string.Join(' ', args.Skip(1)).Trim();
        if (title.Length == 0)
        {
            Console.Error.WriteLine("Please provide a task description.");
            return 1;
        }

        var task = new TaskItem
        {
            Id = tasks.Count == 0 ? 1 : tasks.Max(existing => existing.Id) + 1,
            Title = title
        };

        tasks.Add(task);
        Store.Save(tasks);
        Console.WriteLine($"Added task {task.Id}: {task.Title}");
        return 0;
    }

    private static int ListTasks(List<TaskItem> tasks)
    {
        if (tasks.Count == 0)
        {
            Console.WriteLine("No tasks yet. Add one with: dotnet run -- add \"Your task\"");
            return 0;
        }

        foreach (var task in tasks.OrderBy(task => task.Id))
        {
            var status = task.IsCompleted ? "x" : " ";
            Console.WriteLine($"[{status}] {task.Id}: {task.Title}");
        }

        return 0;
    }

    private static int SetTaskCompleted(List<TaskItem> tasks, string[] args, bool completed)
    {
        if (!TryGetTaskId(args, out var id))
        {
            return 1;
        }

        var task = tasks.SingleOrDefault(task => task.Id == id);
        if (task is null)
        {
            Console.Error.WriteLine($"Task {id} was not found.");
            return 1;
        }

        task.IsCompleted = completed;
        Store.Save(tasks);
        Console.WriteLine($"Completed task {id}: {task.Title}");
        return 0;
    }

    private static int DeleteTask(List<TaskItem> tasks, string[] args)
    {
        if (!TryGetTaskId(args, out var id))
        {
            return 1;
        }

        var task = tasks.SingleOrDefault(task => task.Id == id);
        if (task is null)
        {
            Console.Error.WriteLine($"Task {id} was not found.");
            return 1;
        }

        tasks.Remove(task);
        Store.Save(tasks);
        Console.WriteLine($"Deleted task {id}: {task.Title}");
        return 0;
    }

    private static bool TryGetTaskId(string[] args, out int id)
    {
        id = 0;
        if (args.Length == 2 && int.TryParse(args[1], out id) && id > 0)
        {
            return true;
        }

        Console.Error.WriteLine("Please provide a valid task ID.");
        return false;
    }

    private static void PrintUsage()
    {
        Console.WriteLine("""
            Task Tracker

            Usage:
              dotnet run -- add "Task description"
              dotnet run -- list
              dotnet run -- complete <id>
              dotnet run -- delete <id>
              dotnet run -- help
            """);
    }
}
