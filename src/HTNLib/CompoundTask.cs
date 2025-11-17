namespace HTNLib;

public sealed class CompoundTask : ITask
{
    public string Name { get; }
    public bool IsCompound => true;
    
    private readonly List<Method> _methods;

    public IReadOnlyList<Method> Methods => _methods;

    public CompoundTask(string name)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        _methods = new List<Method>();
    }

    public void AddMethod(Method method)
    {
        _methods.Add(method ?? throw new ArgumentNullException(nameof(method)));
    }

    public override string ToString() => $"CompoundTask({Name}, {_methods.Count} methods)";
}
