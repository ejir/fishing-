namespace HTNLib.Tests;

public class CompoundTaskTests
{
    [Fact]
    public void Constructor_ShouldSetName()
    {
        var task = new CompoundTask("TestCompoundTask");
        
        Assert.Equal("TestCompoundTask", task.Name);
        Assert.True(task.IsCompound);
        Assert.Empty(task.Methods);
    }

    [Fact]
    public void Constructor_WithNullName_ShouldThrowException()
    {
        Assert.Throws<ArgumentNullException>(() => new CompoundTask(null!));
    }

    [Fact]
    public void AddMethod_ShouldAddMethodToList()
    {
        var task = new CompoundTask("TestTask");
        var method = new Method("Method1");
        
        task.AddMethod(method);
        
        Assert.Single(task.Methods);
        Assert.Equal(method, task.Methods[0]);
    }

    [Fact]
    public void AddMethod_WithNull_ShouldThrowException()
    {
        var task = new CompoundTask("TestTask");
        
        Assert.Throws<ArgumentNullException>(() => task.AddMethod(null!));
    }

    [Fact]
    public void AddMethod_Multiple_ShouldMaintainOrder()
    {
        var task = new CompoundTask("TestTask");
        var method1 = new Method("Method1");
        var method2 = new Method("Method2");
        var method3 = new Method("Method3");
        
        task.AddMethod(method1);
        task.AddMethod(method2);
        task.AddMethod(method3);
        
        Assert.Equal(3, task.Methods.Count);
        Assert.Equal("Method1", task.Methods[0].Name);
        Assert.Equal("Method2", task.Methods[1].Name);
        Assert.Equal("Method3", task.Methods[2].Name);
    }
}
