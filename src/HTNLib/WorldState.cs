namespace HTNLib;

public sealed class WorldState : IWorldState
{
    private readonly Dictionary<string, object> _state;

    public WorldState()
    {
        _state = new Dictionary<string, object>();
    }

    private WorldState(Dictionary<string, object> state)
    {
        _state = new Dictionary<string, object>(state);
    }

    public T GetState<T>(string key)
    {
        if (_state.TryGetValue(key, out var value) && value is T typedValue)
        {
            return typedValue;
        }
        return default!;
    }

    public void SetState<T>(string key, T value)
    {
        if (value is null)
        {
            _state.Remove(key);
        }
        else
        {
            _state[key] = value;
        }
    }

    public bool HasState(string key)
    {
        return _state.ContainsKey(key);
    }

    public IWorldState Clone()
    {
        return new WorldState(_state);
    }

    public override string ToString()
    {
        return string.Join(", ", _state.Select(kvp => $"{kvp.Key}={kvp.Value}"));
    }
}
