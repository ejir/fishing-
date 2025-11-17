# HTN Library for C# with NativeAOT Support

A high-performance Hierarchical Task Network (HTN) planning library for C# that fully supports NativeAOT compilation.

## Features

- ✅ **NativeAOT Compatible**: Fully supports ahead-of-time compilation for maximum performance
- ✅ **Trim-Safe**: Optimized for trimmed deployments
- ✅ **Simple API**: Easy-to-use fluent interface
- ✅ **Type-Safe**: Strongly typed with nullable reference types enabled
- ✅ **Well-Tested**: Comprehensive unit test coverage
- ✅ **Zero Reflection**: No reflection used, ensuring AOT compatibility
- ✅ **Game AI Ready**: Perfect for game development and AI systems

## What is HTN Planning?

Hierarchical Task Network (HTN) planning is an AI planning technique used extensively in game development and robotics. It decomposes high-level goals (compound tasks) into sequences of low-level actions (primitive tasks) based on the current world state and preconditions.

### Key Concepts

- **Domain**: Contains all tasks and defines the planning space
- **WorldState**: Represents the current state of the world
- **Tasks**: Either primitive (executable) or compound (decomposable)
- **Methods**: Ways to decompose compound tasks into subtasks
- **Planner**: Creates plans by decomposing tasks and checking preconditions

## Installation

Add the HTNLib project to your solution:

```bash
dotnet add reference path/to/HTNLib/HTNLib.csproj
```

## Quick Start

```csharp
using HTNLib;

// Create a domain
var domain = new Domain();

// Define primitive tasks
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

// Create a method to decompose compound task
var method = new Method("GetThroughDoor");
method.AddSubtask(pickupKey);
method.AddSubtask(openDoor);

// Create compound task
var enterRoom = new CompoundTask("EnterRoom");
enterRoom.AddMethod(method);

// Set as root task
domain.SetRootTask(enterRoom);

// Create world state
var worldState = new WorldState();
worldState.SetState("hasKey", false);
worldState.SetState("doorOpen", false);

// Plan and execute
var planner = new HTNPlanner(domain);
var plan = planner.CreatePlan(worldState);

if (plan != null)
{
    Console.WriteLine(plan); // Output: Plan with 2 tasks: [PickupKey -> OpenDoor]
    
    foreach (var task in plan.Tasks)
    {
        task.Execute(worldState);
    }
}
```

## Building for NativeAOT

The example project is already configured for NativeAOT. To publish:

```bash
cd examples/HTNLib.Example
dotnet publish -c Release
```

The library is marked as AOT-compatible with the following settings:

```xml
<IsAotCompatible>true</IsAotCompatible>
<EnableTrimAnalyzer>true</EnableTrimAnalyzer>
<IsTrimmable>true</IsTrimmable>
```

## Running Tests

```bash
cd tests/HTNLib.Tests
dotnet test
```

## Running Examples

```bash
cd examples/HTNLib.Example
dotnet run
```

The example project includes four scenarios:

1. **Simple Task Planning**: Basic task execution
2. **Compound Task with Methods**: Weather-based decision making
3. **Complex Game AI**: Combat scenario with health management
4. **Resource Gathering AI**: Multi-step resource collection

## Architecture

```
HTNLib/
├── IWorldState.cs         - World state interface
├── WorldState.cs          - Concrete world state implementation
├── ITask.cs              - Base task interface
├── PrimitiveTask.cs      - Executable tasks
├── CompoundTask.cs       - Tasks that decompose into subtasks
├── Method.cs             - Decomposition methods
├── Domain.cs             - Task domain container
├── Plan.cs               - Generated plan container
└── HTNPlanner.cs         - Planning algorithm
```

## Best Practices

### 1. Keep State Simple
Use simple value types in WorldState for best performance:

```csharp
worldState.SetState("health", 100);
worldState.SetState("hasWeapon", true);
worldState.SetState("position", "forest");
```

### 2. Order Methods by Priority
Methods are evaluated in order. Put more specific methods first:

```csharp
compoundTask.AddMethod(specialCaseMethod);
compoundTask.AddMethod(generalCaseMethod);
```

### 3. Use Clear Preconditions
Make preconditions explicit and easy to understand:

```csharp
var task = new PrimitiveTask("Attack")
{
    Precondition = state => 
        state.GetState<bool>("hasWeapon") && 
        state.GetState<int>("ammo") > 0 &&
        state.GetState<bool>("enemyInRange")
};
```

### 4. Keep Tasks Focused
Each primitive task should do one thing:

```csharp
// Good
var moveTask = new PrimitiveTask("Move");
var attackTask = new PrimitiveTask("Attack");

// Avoid
var moveAndAttackTask = new PrimitiveTask("MoveAndAttack"); // Too complex
```

## Performance Considerations

- **NativeAOT**: The library is designed to work with NativeAOT, resulting in faster startup and lower memory usage
- **No Allocations in Hot Path**: Plan execution minimizes allocations
- **Value Types**: Use value types in WorldState when possible
- **Immutable Plans**: Plans are immutable once created

## Use Cases

- **Game AI**: Enemy behavior, NPC decision making
- **Robotics**: Task planning and execution
- **Simulation**: Agent behavior in simulations
- **Automation**: Workflow planning and execution

## License

This project is licensed under the Mozilla Public License 2.0. See the LICENSE file for details.

## Contributing

Contributions are welcome! Please ensure:

- All tests pass
- Code follows existing style conventions
- NativeAOT compatibility is maintained
- No reflection is used

## Roadmap

- [ ] Async task execution support
- [ ] Plan debugging and visualization tools
- [ ] Performance benchmarks
- [ ] Additional examples (RTS game, puzzle solver)
- [ ] Plan caching and reuse optimization

## Credits

Based on HTN planning principles used in games like F.E.A.R., Killzone, and Horizon Zero Dawn.
