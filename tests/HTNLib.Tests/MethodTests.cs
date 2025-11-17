namespace HTNLib.Tests;

public class MethodTests
{
    [Fact]
    public void Constructor_ShouldSetName()
    {
        var method = new Method("TestMethod");
        
        Assert.Equal("TestMethod", method.Name);
        Assert.Empty(method.Subtasks);
    }

    [Fact]
    public void Constructor_WithNullName_ShouldThrowException()
    {
        Assert.Throws<ArgumentNullException>(() => new Method(null!));
    }

    [Fact]
    public void AddSubtask_ShouldAddTaskToList()
    {
        var method = new Method("TestMethod");
        var task = new PrimitiveTask("Task1");
        
        method.AddSubtask(task);
        
        Assert.Single(method.Subtasks);
        Assert.Equal(task, method.Subtasks[0]);
    }

    [Fact]
    public void AddSubtask_WithNull_ShouldThrowException()
    {
        var method = new Method("TestMethod");
        
        Assert.Throws<ArgumentNullException>(() => method.AddSubtask(null!));
    }

    [Fact]
    public void CheckPrecondition_WithNoPrecondition_ShouldReturnTrue()
    {
        var method = new Method("TestMethod");
        var state = new WorldState();
        
        Assert.True(method.CheckPrecondition(state));
    }

    [Fact]
    public void CheckPrecondition_ShouldEvaluatePrecondition()
    {
        var method = new Method("TestMethod")
        {
            Precondition = state => state.GetState<bool>("hasKey")
        };
        
        var state1 = new WorldState();
        state1.SetState("hasKey", false);
        Assert.False(method.CheckPrecondition(state1));
        
        var state2 = new WorldState();
        state2.SetState("hasKey", true);
        Assert.True(method.CheckPrecondition(state2));
    }

    [Fact]
    public void AddSubtask_Multiple_ShouldMaintainOrder()
    {
        var method = new Method("TestMethod");
        var task1 = new PrimitiveTask("Task1");
        var task2 = new PrimitiveTask("Task2");
        var task3 = new PrimitiveTask("Task3");
        
        method.AddSubtask(task1);
        method.AddSubtask(task2);
        method.AddSubtask(task3);
        
        Assert.Equal(3, method.Subtasks.Count);
        Assert.Equal("Task1", method.Subtasks[0].Name);
        Assert.Equal("Task2", method.Subtasks[1].Name);
        Assert.Equal("Task3", method.Subtasks[2].Name);
    }
}
