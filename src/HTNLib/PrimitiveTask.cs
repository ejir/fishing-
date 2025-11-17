namespace HTNLib;

public sealed class PrimitiveTask : ITask
{
    public string Name { get; }
    public bool IsCompound => false;
    
    public Func<IWorldState, bool>? Precondition { get; init; }
    public Action<IWorldState>? Operator { get; init; }

    public PrimitiveTask(string name)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
    }

    public bool CheckPrecondition(IWorldState state)
    {
        return Precondition?.Invoke(state) ?? true;
    }

    public void Execute(IWorldState state)
    {
        Operator?.Invoke(state);
    }

    public override string ToString() => $"PrimitiveTask({Name})";
}
