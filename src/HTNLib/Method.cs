namespace HTNLib;

public sealed class Method
{
    public string Name { get; }
    public Func<IWorldState, bool>? Precondition { get; init; }
    
    private readonly List<ITask> _subtasks;
    
    public IReadOnlyList<ITask> Subtasks => _subtasks;

    public Method(string name)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        _subtasks = new List<ITask>();
    }

    public void AddSubtask(ITask task)
    {
        _subtasks.Add(task ?? throw new ArgumentNullException(nameof(task)));
    }

    public bool CheckPrecondition(IWorldState state)
    {
        return Precondition?.Invoke(state) ?? true;
    }

    public override string ToString() => $"Method({Name}, {_subtasks.Count} subtasks)";
}
