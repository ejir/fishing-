# Quick Start Guide

Get started with the HTN Library in 5 minutes!

## Installation

```bash
# Clone or download the repository
git clone <repository-url>
cd HTNLibrary

# Build the solution
dotnet build

# Run tests
dotnet test

# Run example
dotnet run --project examples/HTNLib.Example/HTNLib.Example.csproj
```

## Your First HTN Plan

Create a new console application and reference HTNLib:

```bash
dotnet new console -n MyHTNApp
cd MyHTNApp
dotnet add reference ../path/to/HTNLib/HTNLib.csproj
```

### Simple Example: Make Coffee

```csharp
using HTNLib;

// Create a domain
var domain = new Domain();

// Define primitive tasks
var grindBeans = new PrimitiveTask("GrindBeans")
{
    Precondition = state => state.GetState<bool>("hasBeans"),
    Operator = state =>
    {
        Console.WriteLine("Grinding coffee beans...");
        state.SetState("hasGroundCoffee", true);
    }
};

var boilWater = new PrimitiveTask("BoilWater")
{
    Operator = state =>
    {
        Console.WriteLine("Boiling water...");
        state.SetState("hasHotWater", true);
    }
};

var brew = new PrimitiveTask("Brew")
{
    Precondition = state => 
        state.GetState<bool>("hasGroundCoffee") && 
        state.GetState<bool>("hasHotWater"),
    Operator = state =>
    {
        Console.WriteLine("Brewing coffee...");
        state.SetState("hasCoffee", true);
    }
};

// Create a method that combines these tasks
var method = new Method("MakeCoffeeMethod");
method.AddSubtask(grindBeans);
method.AddSubtask(boilWater);
method.AddSubtask(brew);

// Create compound task
var makeCoffee = new CompoundTask("MakeCoffee");
makeCoffee.AddMethod(method);

// Set as root task
domain.SetRootTask(makeCoffee);

// Create initial world state
var worldState = new WorldState();
worldState.SetState("hasBeans", true);
worldState.SetState("hasGroundCoffee", false);
worldState.SetState("hasHotWater", false);
worldState.SetState("hasCoffee", false);

// Create planner and generate plan
var planner = new HTNPlanner(domain);
var plan = planner.CreatePlan(worldState);

// Execute the plan
if (plan != null)
{
    Console.WriteLine($"Plan created: {plan}\n");
    
    foreach (var task in plan.Tasks)
    {
        task.Execute(worldState);
    }
    
    Console.WriteLine("\nCoffee is ready!");
}
```

**Output:**
```
Plan created: Plan with 3 tasks: [GrindBeans -> BoilWater -> Brew]

Grinding coffee beans...
Boiling water...
Brewing coffee...

Coffee is ready!
```

## Key Concepts in 30 Seconds

### 1. World State
Stores the current state of your world:
```csharp
worldState.SetState("health", 100);
worldState.SetState("hasKey", true);
var health = worldState.GetState<int>("health");
```

### 2. Primitive Tasks
Actions that can be executed directly:
```csharp
var task = new PrimitiveTask("Attack")
{
    Precondition = state => state.GetState<bool>("hasWeapon"),
    Operator = state => state.SetState("enemyHealth", 0)
};
```

### 3. Compound Tasks
Tasks that decompose into subtasks:
```csharp
var compound = new CompoundTask("DefeatEnemy");
compound.AddMethod(method1);  // Try this first
compound.AddMethod(method2);  // Fallback
```

### 4. Methods
Strategies for decomposing compound tasks:
```csharp
var method = new Method("SneakAttack")
{
    Precondition = state => state.GetState<bool>("isStealthy")
};
method.AddSubtask(sneakTask);
method.AddSubtask(attackTask);
```

### 5. Domain
Container for all tasks:
```csharp
var domain = new Domain();
domain.AddTask(task1);
domain.AddTask(task2);
domain.SetRootTask(mainGoal);
```

### 6. Planner
Generates executable plans:
```csharp
var planner = new HTNPlanner(domain);
var plan = planner.CreatePlan(worldState);
```

## Common Patterns

### Pattern 1: Conditional Execution
```csharp
var healthyMethod = new Method("AttackDirectly")
{
    Precondition = state => state.GetState<int>("health") > 50
};
healthyMethod.AddSubtask(attackTask);

var lowHealthMethod = new Method("HealThenAttack")
{
    Precondition = state => state.GetState<int>("health") <= 50
};
lowHealthMethod.AddSubtask(healTask);
lowHealthMethod.AddSubtask(attackTask);

var combatTask = new CompoundTask("Combat");
combatTask.AddMethod(healthyMethod);
combatTask.AddMethod(lowHealthMethod);
```

### Pattern 2: Resource Management
```csharp
var gatherResource = new PrimitiveTask("GatherWood")
{
    Precondition = state => state.GetState<int>("wood") < 100,
    Operator = state =>
    {
        var wood = state.GetState<int>("wood");
        state.SetState("wood", wood + 10);
    }
};
```

### Pattern 3: Sequential Dependencies
```csharp
// Tasks execute in order added to method
var buildMethod = new Method("BuildHouse");
buildMethod.AddSubtask(gatherWoodTask);    // 1st
buildMethod.AddSubtask(gatherStoneTask);   // 2nd
buildMethod.AddSubtask(buildFoundationTask); // 3rd
buildMethod.AddSubtask(buildWallsTask);    // 4th
buildMethod.AddSubtask(buildRoofTask);     // 5th
```

## Next Steps

### Learn More
- Read [README.md](README.md) for detailed documentation
- Check [TESTING.md](TESTING.md) for testing guidelines
- See [NATIVEAOT.md](NATIVEAOT.md) for AOT compilation
- Review [PROJECT_STRUCTURE.md](PROJECT_STRUCTURE.md) for architecture

### Run Examples
```bash
cd examples/HTNLib.Example
dotnet run
```

The example project includes:
1. Simple task planning
2. Weather-based decisions
3. Game AI combat scenario
4. Resource gathering AI

### Write Tests
```bash
cd tests/HTNLib.Tests
dotnet test
```

Study existing tests to learn best practices.

## Troubleshooting

### Plan Returns Null
**Cause**: Preconditions not met or no valid method found

**Solution**: Check your preconditions and world state:
```csharp
if (plan == null)
{
    Console.WriteLine("Failed to create plan!");
    Console.WriteLine($"Current state: {worldState}");
}
```

### Task Not Executing
**Cause**: Precondition fails at execution time

**Solution**: Verify preconditions before execution:
```csharp
foreach (var task in plan.Tasks)
{
    if (task.CheckPrecondition(worldState))
    {
        task.Execute(worldState);
    }
    else
    {
        Console.WriteLine($"Cannot execute {task.Name}");
    }
}
```

### State Not Updating
**Cause**: Using wrong generic type

**Solution**: Be consistent with types:
```csharp
// ❌ Wrong
worldState.SetState("health", 100);      // int
var health = worldState.GetState<float>("health"); // float - returns 0

// ✅ Correct
worldState.SetState("health", 100);      // int
var health = worldState.GetState<int>("health");   // int - returns 100
```

## Tips for Success

1. **Start Simple**: Begin with primitive tasks, add complexity gradually
2. **Test Preconditions**: Always verify your preconditions work as expected
3. **Order Methods**: Put more specific methods before general ones
4. **Keep State Small**: Use simple value types for world state
5. **One Task, One Job**: Keep primitive tasks focused and single-purpose

## Need Help?

- Check the comprehensive tests in `tests/HTNLib.Tests/`
- Review examples in `examples/HTNLib.Example/`
- Read the full documentation in `README.md`
- Study the source code - it's well-commented!

## What's Next?

Now that you know the basics:
- Build a simple game AI
- Create a puzzle solver
- Implement an NPC behavior system
- Try NativeAOT compilation for performance

Happy planning! 🎯
