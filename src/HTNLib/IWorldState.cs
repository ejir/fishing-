namespace HTNLib;

public interface IWorldState
{
    T GetState<T>(string key);
    void SetState<T>(string key, T value);
    bool HasState(string key);
    IWorldState Clone();
}
