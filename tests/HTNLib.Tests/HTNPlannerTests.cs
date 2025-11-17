namespace HTNLib.Tests;

public class HTNPlannerTests
{
    [Fact]
    public void Constructor_WithNullDomain_ShouldThrowException()
    {
        Assert.Throws<ArgumentNullException>(() => new HTNPlanner(null!));
    }

    [Fact]
    public void CreatePlan_WithNullWorldState_ShouldThrowException()
    {
        var domain = new Domain();
        var planner = new HTNPlanner(domain);
        
        Assert.Throws<ArgumentNullException>(() => planner.CreatePlan(null!));
    }

    [Fact]
    public void CreatePlan_WithNoRootTask_ShouldReturnNull()
    {
        var domain = new Domain();
        var planner = new HTNPlanner(domain);
        var state = new WorldState();
        
        var plan = planner.CreatePlan(state);
        
        Assert.Null(plan);
    }

    [Fact]
    public void CreatePlan_WithSimplePrimitiveTask_ShouldCreatePlan()
    {
        var domain = new Domain();
        var task = new PrimitiveTask("DoSomething")
        {
            Operator = state => state.SetState("done", true)
        };
        
        domain.SetRootTask(task);
        
        var planner = new HTNPlanner(domain);
        var state = new WorldState();
        
        var plan = planner.CreatePlan(state);
        
        Assert.NotNull(plan);
        Assert.Single(plan.Tasks);
        Assert.Equal("DoSomething", plan.Tasks[0].Name);
    }

    [Fact]
    public void CreatePlan_WithPreconditionFailed_ShouldReturnNull()
    {
        var domain = new Domain();
        var task = new PrimitiveTask("LockedAction")
        {
            Precondition = state => state.GetState<bool>("hasKey"),
            Operator = state => state.SetState("doorOpen", true)
        };
        
        domain.SetRootTask(task);
        
        var planner = new HTNPlanner(domain);
        var state = new WorldState();
        state.SetState("hasKey", false);
        
        var plan = planner.CreatePlan(state);
        
        Assert.Null(plan);
    }

    [Fact]
    public void CreatePlan_WithCompoundTask_ShouldDecompose()
    {
        var domain = new Domain();
        
        var pickupKey = new PrimitiveTask("PickupKey")
        {
            Precondition = state => !state.GetState<bool>("hasKey"),
            Operator = state => state.SetState("hasKey", true)
        };
        
        var openDoor = new PrimitiveTask("OpenDoor")
        {
            Precondition = state => state.GetState<bool>("hasKey"),
            Operator = state => state.SetState("doorOpen", true)
        };
        
        var method = new Method("GetThroughDoor");
        method.AddSubtask(pickupKey);
        method.AddSubtask(openDoor);
        
        var compoundTask = new CompoundTask("EnterRoom");
        compoundTask.AddMethod(method);
        
        domain.SetRootTask(compoundTask);
        
        var planner = new HTNPlanner(domain);
        var state = new WorldState();
        state.SetState("hasKey", false);
        state.SetState("doorOpen", false);
        
        var plan = planner.CreatePlan(state);
        
        Assert.NotNull(plan);
        Assert.Equal(2, plan.Tasks.Count);
        Assert.Equal("PickupKey", plan.Tasks[0].Name);
        Assert.Equal("OpenDoor", plan.Tasks[1].Name);
    }

    [Fact]
    public void CreatePlan_WithMultipleMethods_ShouldChooseFirstValid()
    {
        var domain = new Domain();
        
        var useKey = new PrimitiveTask("UseKey")
        {
            Precondition = state => state.GetState<bool>("hasKey"),
            Operator = state => state.SetState("doorOpen", true)
        };
        
        var breakDoor = new PrimitiveTask("BreakDoor")
        {
            Operator = state => state.SetState("doorOpen", true)
        };
        
        var methodWithKey = new Method("UseKeyMethod")
        {
            Precondition = state => state.GetState<bool>("hasKey")
        };
        methodWithKey.AddSubtask(useKey);
        
        var methodWithoutKey = new Method("BreakDoorMethod");
        methodWithoutKey.AddSubtask(breakDoor);
        
        var compoundTask = new CompoundTask("OpenDoor");
        compoundTask.AddMethod(methodWithKey);
        compoundTask.AddMethod(methodWithoutKey);
        
        domain.SetRootTask(compoundTask);
        
        var planner = new HTNPlanner(domain);
        var state = new WorldState();
        state.SetState("hasKey", false);
        
        var plan = planner.CreatePlan(state);
        
        Assert.NotNull(plan);
        Assert.Single(plan.Tasks);
        Assert.Equal("BreakDoor", plan.Tasks[0].Name);
    }

    [Fact]
    public void CreatePlan_WithNestedCompoundTasks_ShouldFullyDecompose()
    {
        var domain = new Domain();
        
        var walkToKey = new PrimitiveTask("WalkToKey")
        {
            Operator = state => state.SetState("atKey", true)
        };
        
        var pickupKey = new PrimitiveTask("PickupKey")
        {
            Precondition = state => state.GetState<bool>("atKey"),
            Operator = state => state.SetState("hasKey", true)
        };
        
        var getKeyMethod = new Method("GetKeyMethod");
        getKeyMethod.AddSubtask(walkToKey);
        getKeyMethod.AddSubtask(pickupKey);
        
        var getKeyTask = new CompoundTask("GetKey");
        getKeyTask.AddMethod(getKeyMethod);
        
        var openDoor = new PrimitiveTask("OpenDoor")
        {
            Precondition = state => state.GetState<bool>("hasKey"),
            Operator = state => state.SetState("doorOpen", true)
        };
        
        var mainMethod = new Method("MainMethod");
        mainMethod.AddSubtask(getKeyTask);
        mainMethod.AddSubtask(openDoor);
        
        var mainTask = new CompoundTask("EnterRoom");
        mainTask.AddMethod(mainMethod);
        
        domain.AddTask(getKeyTask);
        domain.SetRootTask(mainTask);
        
        var planner = new HTNPlanner(domain);
        var state = new WorldState();
        state.SetState("atKey", false);
        state.SetState("hasKey", false);
        
        var plan = planner.CreatePlan(state);
        
        Assert.NotNull(plan);
        Assert.Equal(3, plan.Tasks.Count);
        Assert.Equal("WalkToKey", plan.Tasks[0].Name);
        Assert.Equal("PickupKey", plan.Tasks[1].Name);
        Assert.Equal("OpenDoor", plan.Tasks[2].Name);
    }
}
