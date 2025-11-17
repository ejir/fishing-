namespace HTNLib;

public sealed class Plan
{
    private readonly List<PrimitiveTask> _tasks;

    public IReadOnlyList<PrimitiveTask> Tasks => _tasks;

    public Plan()
    {
        _tasks = new List<PrimitiveTask>();
    }

    public void AddTask(PrimitiveTask task)
    {
        _tasks.Add(task ?? throw new ArgumentNullException(nameof(task)));
    }

    public void Clear()
    {
        _tasks.Clear();
    }

    public override string ToString()
    {
        return $"Plan with {_tasks.Count} tasks: [{string.Join(" -> ", _tasks.Select(t => t.Name))}]";
    }
}
