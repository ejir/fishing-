namespace HTNLib.Tests;

public class PlanTests
{
    [Fact]
    public void Constructor_ShouldCreateEmptyPlan()
    {
        var plan = new Plan();
        
        Assert.Empty(plan.Tasks);
    }

    [Fact]
    public void AddTask_ShouldAddTaskToPlan()
    {
        var plan = new Plan();
        var task = new PrimitiveTask("Task1");
        
        plan.AddTask(task);
        
        Assert.Single(plan.Tasks);
        Assert.Equal(task, plan.Tasks[0]);
    }

    [Fact]
    public void AddTask_WithNull_ShouldThrowException()
    {
        var plan = new Plan();
        
        Assert.Throws<ArgumentNullException>(() => plan.AddTask(null!));
    }

    [Fact]
    public void AddTask_Multiple_ShouldMaintainOrder()
    {
        var plan = new Plan();
        var task1 = new PrimitiveTask("Task1");
        var task2 = new PrimitiveTask("Task2");
        var task3 = new PrimitiveTask("Task3");
        
        plan.AddTask(task1);
        plan.AddTask(task2);
        plan.AddTask(task3);
        
        Assert.Equal(3, plan.Tasks.Count);
        Assert.Equal("Task1", plan.Tasks[0].Name);
        Assert.Equal("Task2", plan.Tasks[1].Name);
        Assert.Equal("Task3", plan.Tasks[2].Name);
    }

    [Fact]
    public void Clear_ShouldRemoveAllTasks()
    {
        var plan = new Plan();
        plan.AddTask(new PrimitiveTask("Task1"));
        plan.AddTask(new PrimitiveTask("Task2"));
        
        plan.Clear();
        
        Assert.Empty(plan.Tasks);
    }

    [Fact]
    public void ToString_ShouldFormatPlanCorrectly()
    {
        var plan = new Plan();
        plan.AddTask(new PrimitiveTask("Task1"));
        plan.AddTask(new PrimitiveTask("Task2"));
        
        var str = plan.ToString();
        
        Assert.Contains("Plan with 2 tasks", str);
        Assert.Contains("Task1", str);
        Assert.Contains("Task2", str);
    }
}
