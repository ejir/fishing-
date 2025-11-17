namespace HTNLib.Tests;

public class WorldStateTests
{
    [Fact]
    public void SetState_ShouldStoreValue()
    {
        var state = new WorldState();
        state.SetState("health", 100);
        
        Assert.Equal(100, state.GetState<int>("health"));
    }

    [Fact]
    public void GetState_ShouldReturnDefaultIfNotSet()
    {
        var state = new WorldState();
        
        Assert.Equal(0, state.GetState<int>("nonexistent"));
    }

    [Fact]
    public void HasState_ShouldReturnTrueIfExists()
    {
        var state = new WorldState();
        state.SetState("hasWeapon", true);
        
        Assert.True(state.HasState("hasWeapon"));
        Assert.False(state.HasState("nonexistent"));
    }

    [Fact]
    public void Clone_ShouldCreateIndependentCopy()
    {
        var original = new WorldState();
        original.SetState("value", 42);
        
        var clone = original.Clone();
        clone.SetState("value", 100);
        
        Assert.Equal(42, original.GetState<int>("value"));
        Assert.Equal(100, clone.GetState<int>("value"));
    }

    [Fact]
    public void SetState_WithNull_ShouldRemoveKey()
    {
        var state = new WorldState();
        state.SetState("key", "value");
        Assert.True(state.HasState("key"));
        
        state.SetState<string>("key", null!);
        Assert.False(state.HasState("key"));
    }

    [Fact]
    public void SetState_ShouldSupportDifferentTypes()
    {
        var state = new WorldState();
        state.SetState("int", 42);
        state.SetState("string", "hello");
        state.SetState("bool", true);
        state.SetState("double", 3.14);
        
        Assert.Equal(42, state.GetState<int>("int"));
        Assert.Equal("hello", state.GetState<string>("string"));
        Assert.True(state.GetState<bool>("bool"));
        Assert.Equal(3.14, state.GetState<double>("double"));
    }
}
