# Testing Guide

This document describes the comprehensive test suite for the HTN Library.

## Test Coverage

The test suite includes **46 unit tests** covering all major components:

### WorldState Tests (7 tests)
- `SetState_ShouldStoreValue`: Verifies state storage
- `GetState_ShouldReturnDefaultIfNotSet`: Tests default value retrieval
- `HasState_ShouldReturnTrueIfExists`: Checks state existence
- `Clone_ShouldCreateIndependentCopy`: Validates state cloning
- `SetState_WithNull_ShouldRemoveKey`: Tests key removal
- `SetState_ShouldSupportDifferentTypes`: Multi-type support

### PrimitiveTask Tests (6 tests)
- `Constructor_ShouldSetName`: Basic initialization
- `Constructor_WithNullName_ShouldThrowException`: Null safety
- `CheckPrecondition_WithNoPrecondition_ShouldReturnTrue`: Default behavior
- `CheckPrecondition_ShouldEvaluatePrecondition`: Precondition logic
- `Execute_ShouldApplyOperator`: Operator execution
- `Execute_WithNoOperator_ShouldNotThrow`: Safety with missing operator

### CompoundTask Tests (5 tests)
- `Constructor_ShouldSetName`: Initialization
- `Constructor_WithNullName_ShouldThrowException`: Null safety
- `AddMethod_ShouldAddMethodToList`: Method addition
- `AddMethod_WithNull_ShouldThrowException`: Null safety
- `AddMethod_Multiple_ShouldMaintainOrder`: Method ordering

### Method Tests (6 tests)
- `Constructor_ShouldSetName`: Initialization
- `Constructor_WithNullName_ShouldThrowException`: Null safety
- `AddSubtask_ShouldAddTaskToList`: Subtask addition
- `AddSubtask_WithNull_ShouldThrowException`: Null safety
- `CheckPrecondition_WithNoPrecondition_ShouldReturnTrue`: Default behavior
- `CheckPrecondition_ShouldEvaluatePrecondition`: Precondition evaluation
- `AddSubtask_Multiple_ShouldMaintainOrder`: Task ordering

### Domain Tests (7 tests)
- `AddTask_ShouldStoreTask`: Task storage
- `AddTask_WithNull_ShouldThrowException`: Null safety
- `GetTask_WithNonexistentTask_ShouldReturnNull`: Missing task handling
- `SetRootTask_ShouldStoreRootTask`: Root task setting
- `SetRootTask_WithNull_ShouldThrowException`: Null safety
- `SetRootTask_ShouldAutoAddTaskIfNotExists`: Auto-registration
- `GetAllTasks_ShouldReturnAllAddedTasks`: Task retrieval
- `GetRootTask_WithNoRootSet_ShouldReturnNull`: Default behavior

### Plan Tests (5 tests)
- `Constructor_ShouldCreateEmptyPlan`: Initialization
- `AddTask_ShouldAddTaskToPlan`: Task addition
- `AddTask_WithNull_ShouldThrowException`: Null safety
- `AddTask_Multiple_ShouldMaintainOrder`: Task ordering
- `Clear_ShouldRemoveAllTasks`: Plan clearing
- `ToString_ShouldFormatPlanCorrectly`: String representation

### HTNPlanner Tests (10 tests)
- `Constructor_WithNullDomain_ShouldThrowException`: Null safety
- `CreatePlan_WithNullWorldState_ShouldThrowException`: Null safety
- `CreatePlan_WithNoRootTask_ShouldReturnNull`: Missing root handling
- `CreatePlan_WithSimplePrimitiveTask_ShouldCreatePlan`: Basic planning
- `CreatePlan_WithPreconditionFailed_ShouldReturnNull`: Failed precondition
- `CreatePlan_WithCompoundTask_ShouldDecompose`: Task decomposition
- `CreatePlan_WithMultipleMethods_ShouldChooseFirstValid`: Method selection
- `CreatePlan_WithNestedCompoundTasks_ShouldFullyDecompose`: Nested tasks

## Running Tests

### Run All Tests
```bash
dotnet test
```

### Run Tests with Verbose Output
```bash
dotnet test --verbosity detailed
```

### Run Tests with Code Coverage
```bash
dotnet test --collect:"XPlat Code Coverage"
```

### Run Specific Test Class
```bash
dotnet test --filter "FullyQualifiedName~HTNPlannerTests"
```

### Run Specific Test Method
```bash
dotnet test --filter "FullyQualifiedName~CreatePlan_WithCompoundTask_ShouldDecompose"
```

## Test Structure

Tests follow the **Arrange-Act-Assert** pattern:

```csharp
[Fact]
public void CreatePlan_WithCompoundTask_ShouldDecompose()
{
    // Arrange: Set up domain, tasks, and world state
    var domain = new Domain();
    var pickupKey = new PrimitiveTask("PickupKey") { ... };
    var openDoor = new PrimitiveTask("OpenDoor") { ... };
    // ... more setup

    // Act: Execute the operation
    var plan = planner.CreatePlan(state);

    // Assert: Verify the result
    Assert.NotNull(plan);
    Assert.Equal(2, plan.Tasks.Count);
}
```

## Test Categories

### Unit Tests
All current tests are unit tests - they test individual components in isolation.

### Integration Tests (Future)
Future work may include:
- Multi-domain planning
- State persistence
- Concurrent planning
- Performance benchmarks

## Continuous Integration

Tests are designed to run in CI/CD environments:

```yaml
# Example GitHub Actions
- name: Test
  run: dotnet test --logger trx --results-directory TestResults

- name: Upload Test Results
  uses: actions/upload-artifact@v3
  with:
    name: test-results
    path: TestResults
```

## Code Coverage Goals

Current coverage (estimated):
- **Lines**: >95%
- **Branches**: >90%
- **Methods**: 100%

## Testing Best Practices

### 1. Test Naming
Tests follow the pattern: `MethodName_Scenario_ExpectedBehavior`

```csharp
// ✅ Good
CreatePlan_WithPreconditionFailed_ShouldReturnNull()

// ❌ Avoid
TestPlan()
Test1()
```

### 2. One Assert Per Test (generally)
```csharp
// ✅ Good - focused test
[Fact]
public void AddTask_ShouldAddTaskToPlan()
{
    var plan = new Plan();
    var task = new PrimitiveTask("Task1");
    
    plan.AddTask(task);
    
    Assert.Single(plan.Tasks);
}

// ⚠️ Acceptable when verifying related aspects
[Fact]
public void AddTask_Multiple_ShouldMaintainOrder()
{
    var plan = new Plan();
    plan.AddTask(new PrimitiveTask("Task1"));
    plan.AddTask(new PrimitiveTask("Task2"));
    
    Assert.Equal(2, plan.Tasks.Count);
    Assert.Equal("Task1", plan.Tasks[0].Name);
    Assert.Equal("Task2", plan.Tasks[1].Name);
}
```

### 3. Test Independence
Each test should be independent and not rely on other tests.

### 4. Null Safety
Always test null parameter handling:
```csharp
[Fact]
public void Constructor_WithNullName_ShouldThrowException()
{
    Assert.Throws<ArgumentNullException>(() => new PrimitiveTask(null!));
}
```

## Test Data Builders

For complex test scenarios, consider using builder patterns:

```csharp
public class DomainBuilder
{
    private Domain _domain = new Domain();
    
    public DomainBuilder WithTask(ITask task)
    {
        _domain.AddTask(task);
        return this;
    }
    
    public DomainBuilder WithRootTask(ITask task)
    {
        _domain.SetRootTask(task);
        return this;
    }
    
    public Domain Build() => _domain;
}

// Usage in tests
var domain = new DomainBuilder()
    .WithTask(pickupKey)
    .WithTask(openDoor)
    .WithRootTask(enterRoom)
    .Build();
```

## Performance Tests

While not included in the current suite, performance tests can be added:

```csharp
[Fact]
public void CreatePlan_LargeDecomposition_ShouldCompleteQuickly()
{
    var domain = CreateLargeDomain(); // 1000+ tasks
    var planner = new HTNPlanner(domain);
    var state = new WorldState();
    
    var sw = Stopwatch.StartNew();
    var plan = planner.CreatePlan(state);
    sw.Stop();
    
    Assert.True(sw.ElapsedMilliseconds < 1000, "Planning took too long");
}
```

## Debugging Failed Tests

### Visual Studio
1. Open Test Explorer (Test > Test Explorer)
2. Right-click failed test
3. Select "Debug Selected Tests"

### VS Code
1. Install C# extension
2. Set breakpoint in test
3. Click "Debug Test" in code lens

### Command Line
```bash
# Run with diagnostic output
dotnet test --logger "console;verbosity=detailed"

# Run in debug mode
dotnet test --logger "console;verbosity=detailed" --debug
```

## Contributing Tests

When adding new features:

1. **Write tests first** (TDD approach preferred)
2. **Cover edge cases**: null, empty, boundary conditions
3. **Test both success and failure paths**
4. **Add integration tests** for complex interactions
5. **Update this document** with new test descriptions

## Test Results

Expected output when all tests pass:

```
Test run for HTNLib.Tests.dll (.NETCoreApp,Version=v8.0)
VSTest version 17.11.1 (x64)

Starting test execution, please wait...
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    46, Skipped:     0, Total:    46, Duration: < 1s
```
