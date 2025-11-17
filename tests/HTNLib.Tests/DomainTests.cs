namespace HTNLib.Tests;

public class DomainTests
{
    [Fact]
    public void AddTask_ShouldStoreTask()
    {
        var domain = new Domain();
        var task = new PrimitiveTask("Task1");
        
        domain.AddTask(task);
        
        var retrieved = domain.GetTask("Task1");
        Assert.NotNull(retrieved);
        Assert.Equal("Task1", retrieved.Name);
    }

    [Fact]
    public void AddTask_WithNull_ShouldThrowException()
    {
        var domain = new Domain();
        
        Assert.Throws<ArgumentNullException>(() => domain.AddTask(null!));
    }

    [Fact]
    public void GetTask_WithNonexistentTask_ShouldReturnNull()
    {
        var domain = new Domain();
        
        Assert.Null(domain.GetTask("NonexistentTask"));
    }

    [Fact]
    public void SetRootTask_ShouldStoreRootTask()
    {
        var domain = new Domain();
        var rootTask = new CompoundTask("Root");
        
        domain.SetRootTask(rootTask);
        
        Assert.Equal(rootTask, domain.GetRootTask());
    }

    [Fact]
    public void SetRootTask_WithNull_ShouldThrowException()
    {
        var domain = new Domain();
        
        Assert.Throws<ArgumentNullException>(() => domain.SetRootTask(null!));
    }

    [Fact]
    public void SetRootTask_ShouldAutoAddTaskIfNotExists()
    {
        var domain = new Domain();
        var rootTask = new CompoundTask("Root");
        
        domain.SetRootTask(rootTask);
        
        Assert.NotNull(domain.GetTask("Root"));
    }

    [Fact]
    public void GetAllTasks_ShouldReturnAllAddedTasks()
    {
        var domain = new Domain();
        var task1 = new PrimitiveTask("Task1");
        var task2 = new PrimitiveTask("Task2");
        var task3 = new CompoundTask("Task3");
        
        domain.AddTask(task1);
        domain.AddTask(task2);
        domain.AddTask(task3);
        
        var allTasks = domain.GetAllTasks();
        
        Assert.Equal(3, allTasks.Count);
        Assert.Contains("Task1", allTasks.Keys);
        Assert.Contains("Task2", allTasks.Keys);
        Assert.Contains("Task3", allTasks.Keys);
    }

    [Fact]
    public void GetRootTask_WithNoRootSet_ShouldReturnNull()
    {
        var domain = new Domain();
        
        Assert.Null(domain.GetRootTask());
    }
}
