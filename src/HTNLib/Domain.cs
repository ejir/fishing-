namespace HTNLib;

public sealed class Domain
{
    private readonly Dictionary<string, ITask> _tasks;
    private ITask? _rootTask;

    public Domain()
    {
        _tasks = new Dictionary<string, ITask>();
    }

    public void AddTask(ITask task)
    {
        if (task is null)
        {
            throw new ArgumentNullException(nameof(task));
        }

        _tasks[task.Name] = task;
    }

    public ITask? GetTask(string name)
    {
        _tasks.TryGetValue(name, out var task);
        return task;
    }

    public void SetRootTask(ITask task)
    {
        _rootTask = task ?? throw new ArgumentNullException(nameof(task));
        if (!_tasks.ContainsKey(task.Name))
        {
            AddTask(task);
        }
    }

    public ITask? GetRootTask() => _rootTask;

    public IReadOnlyDictionary<string, ITask> GetAllTasks() => _tasks;
}
