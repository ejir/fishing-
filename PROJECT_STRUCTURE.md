# Project Structure

This document describes the organization and architecture of the HTN Library project.

## Overview

```
HTNLibrary/
├── src/
│   └── HTNLib/                  # Core HTN library
├── tests/
│   └── HTNLib.Tests/            # Unit tests
├── examples/
│   └── HTNLib.Example/          # Example applications
├── LICENSE                       # MPL 2.0 License
├── README.md                     # Main documentation
├── NATIVEAOT.md                 # NativeAOT compilation guide
├── TESTING.md                   # Testing documentation
├── PROJECT_STRUCTURE.md         # This file
└── HTNLibrary.sln               # Solution file
```

## Project Details

### src/HTNLib/ - Core Library

The main HTN planning library with NativeAOT support.

**Target Framework**: .NET 8.0  
**Type**: Class Library  
**Features**: AOT-compatible, trimmable, no reflection

#### Files:

```
HTNLib/
├── HTNLib.csproj              # Project configuration
├── IWorldState.cs             # World state interface
├── WorldState.cs              # World state implementation
├── ITask.cs                   # Base task interface
├── PrimitiveTask.cs           # Executable tasks
├── CompoundTask.cs            # Decomposable tasks
├── Method.cs                  # Task decomposition methods
├── Domain.cs                  # Task domain container
├── Plan.cs                    # Generated plan container
├── HTNPlanner.cs              # Main planning algorithm
└── TaskStatus.cs              # Task execution status enum
```

**Key Classes:**

| Class | Purpose | Key Methods |
|-------|---------|-------------|
| `WorldState` | Stores current world state | `GetState<T>()`, `SetState<T>()`, `Clone()` |
| `PrimitiveTask` | Executable action | `CheckPrecondition()`, `Execute()` |
| `CompoundTask` | Task that decomposes | `AddMethod()` |
| `Method` | Decomposition strategy | `AddSubtask()`, `CheckPrecondition()` |
| `Domain` | Task repository | `AddTask()`, `SetRootTask()` |
| `HTNPlanner` | Planning engine | `CreatePlan()` |
| `Plan` | Sequence of actions | `AddTask()`, `Clear()` |

### tests/HTNLib.Tests/ - Unit Tests

Comprehensive unit test suite using xUnit.

**Target Framework**: .NET 8.0  
**Test Framework**: xUnit 2.9.0  
**Coverage**: 46 tests covering all components

#### Files:

```
HTNLib.Tests/
├── HTNLib.Tests.csproj        # Test project configuration
├── WorldStateTests.cs          # WorldState tests (7 tests)
├── PrimitiveTaskTests.cs       # PrimitiveTask tests (6 tests)
├── CompoundTaskTests.cs        # CompoundTask tests (5 tests)
├── MethodTests.cs              # Method tests (6 tests)
├── DomainTests.cs              # Domain tests (7 tests)
├── PlanTests.cs                # Plan tests (5 tests)
└── HTNPlannerTests.cs          # HTNPlanner tests (10 tests)
```

**Test Categories:**
- Initialization tests
- Null safety tests
- Functional tests
- Edge case tests
- Integration tests

### examples/HTNLib.Example/ - Example Application

Demonstrates HTN library usage with practical scenarios.

**Target Framework**: .NET 8.0  
**Type**: Console Application  
**Features**: NativeAOT enabled

#### Files:

```
HTNLib.Example/
├── HTNLib.Example.csproj      # Example project configuration
└── Program.cs                  # Example implementations
```

**Included Examples:**

1. **Simple Task Planning**
   - Basic primitive task execution
   - Simple operator application

2. **Compound Task with Methods**
   - Weather-based decision making
   - Multiple method selection

3. **Complex Game AI - Combat Scenario**
   - Health management
   - Ammo management
   - Cover mechanics
   - Multi-step planning

4. **Resource Gathering AI**
   - Tool management
   - Navigation
   - Resource collection
   - Base return

## Dependencies

### HTNLib (Core Library)
- **Runtime**: .NET 8.0
- **Dependencies**: None (zero dependencies!)

### HTNLib.Tests
- **Runtime**: .NET 8.0
- **Dependencies**:
  - xUnit (2.9.0)
  - xUnit.runner.visualstudio (2.8.2)
  - Microsoft.NET.Test.Sdk (17.11.0)
  - coverlet.collector (6.0.2)

### HTNLib.Example
- **Runtime**: .NET 8.0
- **Dependencies**:
  - HTNLib (project reference)

## Build Configuration

### HTNLib.csproj

```xml
<PropertyGroup>
  <TargetFramework>net8.0</TargetFramework>
  <ImplicitUsings>enable</ImplicitUsings>
  <Nullable>enable</Nullable>
  <IsAotCompatible>true</IsAotCompatible>
  <EnableTrimAnalyzer>true</EnableTrimAnalyzer>
  <EnableSingleFileAnalyzer>true</EnableSingleFileAnalyzer>
  <IsTrimmable>true</IsTrimmable>
</PropertyGroup>
```

### HTNLib.Example.csproj

```xml
<PropertyGroup>
  <OutputType>Exe</OutputType>
  <TargetFramework>net8.0</TargetFramework>
  <PublishAot>true</PublishAot>
  <InvariantGlobalization>false</InvariantGlobalization>
</PropertyGroup>
```

## Design Patterns

### 1. **Strategy Pattern**
Used in `CompoundTask` with `Method` decomposition strategies.

```csharp
var compoundTask = new CompoundTask("OpenDoor");
compoundTask.AddMethod(useKeyMethod);     // Strategy 1
compoundTask.AddMethod(breakDoorMethod);  // Strategy 2
```

### 2. **Builder Pattern**
Fluent API for constructing complex domains.

```csharp
var task = new PrimitiveTask("Attack")
{
    Precondition = state => state.GetState<bool>("hasWeapon"),
    Operator = state => state.SetState("enemyDefeated", true)
};
```

### 3. **Composite Pattern**
Tasks can contain subtasks (compound tasks contain methods with subtasks).

```csharp
var method = new Method("GetThroughDoor");
method.AddSubtask(pickupKey);
method.AddSubtask(openDoor);
```

### 4. **Prototype Pattern**
`WorldState.Clone()` for state snapshots during planning.

```csharp
var stateCopy = state.Clone();
```

## Architecture Decisions

### Why No Reflection?
- **NativeAOT Compatibility**: Reflection is problematic for AOT
- **Performance**: Direct calls are faster
- **Trimming**: Better for tree shaking

### Why Generic State Storage?
- **Flexibility**: Supports any value type
- **Type Safety**: Generic methods provide compile-time checks
- **Performance**: No boxing for value types

### Why Delegates Over Expressions?
- **AOT Compatible**: `Expression<>` trees don't work well with AOT
- **Simpler**: Easier to use and understand
- **Performance**: Direct invocation without expression compilation

### Why Immutable Plans?
- **Thread Safety**: Plans can be shared safely
- **Predictability**: Plans don't change after creation
- **Debugging**: Easier to reason about

## Extension Points

### Custom World State
Implement `IWorldState` for specialized storage:

```csharp
public class OptimizedWorldState : IWorldState
{
    // Custom implementation
}
```

### Custom Task Types
While not directly supported, you can wrap primitives:

```csharp
public class ConditionalTask
{
    public PrimitiveTask CreateTask(IWorldState state)
    {
        return new PrimitiveTask("Dynamic")
        {
            Precondition = s => CheckCondition(s),
            Operator = s => ApplyEffect(s)
        };
    }
}
```

## Performance Characteristics

### Time Complexity

| Operation | Complexity | Notes |
|-----------|------------|-------|
| `CreatePlan()` | O(n × m) | n = tasks, m = methods per task |
| `WorldState.GetState()` | O(1) | Dictionary lookup |
| `WorldState.SetState()` | O(1) | Dictionary insert |
| `WorldState.Clone()` | O(k) | k = number of state keys |

### Space Complexity

| Structure | Complexity | Notes |
|-----------|------------|-------|
| Domain | O(t) | t = total tasks |
| WorldState | O(k) | k = state variables |
| Plan | O(p) | p = plan length |

## Future Enhancements

### Planned Features
- [ ] Async task execution
- [ ] Plan validation and verification
- [ ] Plan debugging and visualization
- [ ] Performance profiling tools
- [ ] State history tracking
- [ ] Parallel planning
- [ ] Plan caching and reuse

### Potential Optimizations
- [ ] State diff tracking (instead of full clone)
- [ ] Plan pooling to reduce allocations
- [ ] SIMD acceleration for state comparisons
- [ ] Compiled plan execution

## Documentation Files

| File | Purpose |
|------|---------|
| `README.md` | Main project documentation and quick start |
| `NATIVEAOT.md` | NativeAOT compilation guide |
| `TESTING.md` | Testing guide and coverage information |
| `PROJECT_STRUCTURE.md` | This file - project organization |
| `LICENSE` | Mozilla Public License 2.0 |

## Development Workflow

### 1. Make Changes
```bash
# Edit source files in src/HTNLib/
```

### 2. Run Tests
```bash
dotnet test
```

### 3. Test Examples
```bash
dotnet run --project examples/HTNLib.Example/HTNLib.Example.csproj
```

### 4. Build Release
```bash
dotnet build -c Release
```

### 5. Publish NativeAOT
```bash
cd examples/HTNLib.Example
dotnet publish -c Release -r linux-x64
```

## Coding Standards

### Naming Conventions
- **Classes**: PascalCase (`PrimitiveTask`)
- **Interfaces**: IPascalCase (`IWorldState`)
- **Methods**: PascalCase (`CreatePlan`)
- **Parameters**: camelCase (`worldState`)
- **Private fields**: _camelCase (`_tasks`)

### Code Style
- Use explicit types when not obvious
- Enable nullable reference types
- Prefer `readonly` for immutable fields
- Use `sealed` for classes not designed for inheritance

### Comments
- XML documentation for public APIs
- No comments for self-explanatory code
- Explain "why" not "what" in complex logic

## Support and Contact

For issues, questions, or contributions:
- Create an issue in the repository
- Follow the existing code style
- Include tests with new features
- Update documentation as needed
