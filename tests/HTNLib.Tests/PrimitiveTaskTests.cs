namespace HTNLib.Tests;

public class PrimitiveTaskTests
{
    [Fact]
    public void Constructor_ShouldSetName()
    {
        var task = new PrimitiveTask("TestTask");
        
        Assert.Equal("TestTask", task.Name);
        Assert.False(task.IsCompound);
    }

    [Fact]
    public void Constructor_WithNullName_ShouldThrowException()
    {
        Assert.Throws<ArgumentNullException>(() => new PrimitiveTask(null!));
    }

    [Fact]
    public void CheckPrecondition_WithNoPrecondition_ShouldReturnTrue()
    {
        var task = new PrimitiveTask("TestTask");
        var state = new WorldState();
        
        Assert.True(task.CheckPrecondition(state));
    }

    [Fact]
    public void CheckPrecondition_ShouldEvaluatePrecondition()
    {
        var task = new PrimitiveTask("TestTask")
        {
            Precondition = state => state.GetState<int>("value") > 10
        };
        
        var state1 = new WorldState();
        state1.SetState("value", 5);
        Assert.False(task.CheckPrecondition(state1));
        
        var state2 = new WorldState();
        state2.SetState("value", 15);
        Assert.True(task.CheckPrecondition(state2));
    }

    [Fact]
    public void Execute_ShouldApplyOperator()
    {
        var task = new PrimitiveTask("IncreaseHealth")
        {
            Operator = state => state.SetState("health", state.GetState<int>("health") + 10)
        };
        
        var state = new WorldState();
        state.SetState("health", 50);
        
        task.Execute(state);
        
        Assert.Equal(60, state.GetState<int>("health"));
    }

    [Fact]
    public void Execute_WithNoOperator_ShouldNotThrow()
    {
        var task = new PrimitiveTask("TestTask");
        var state = new WorldState();
        
        var exception = Record.Exception(() => task.Execute(state));
        Assert.Null(exception);
    }
}
