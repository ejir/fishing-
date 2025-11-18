# HTN Library Examples

This directory contains examples demonstrating the HTN Library's capabilities.

## Running the Examples

```bash
dotnet run --project HTNLib.Example.csproj
```

## Examples Included

### 1. Simple Task Planning
Basic demonstration of creating and executing a single primitive task.

### 2. Compound Task with Methods
Shows how to use compound tasks with multiple methods that select based on world state (weather example).

### 3. Game AI - Combat Scenario
Demonstrates a combat AI that makes decisions based on health and ammo levels.

### 4. Resource Gathering AI
Shows resource collection and management using HTN planning.

### 5. **Complete Survival Game Example** ⭐
A comprehensive example demonstrating all library features in a cohesive survival game scenario.

#### Features Demonstrated:
- **Complex State Management**: Tracks health, hunger, resources, location, time of day, and threats
- **Multiple Compound Tasks**: Hierarchical decomposition of high-level survival goals
- **Dynamic Replanning**: World state changes trigger different planning strategies
- **Conditional Methods**: Different survival strategies based on current conditions:
  - Emergency response (low health, nearby enemies)
  - Night survival (camping, resting)
  - Food gathering (hunting vs fishing)
  - Shelter building (resource gathering, construction)
  - Normal exploration and crafting
- **Nested Compound Tasks**: Demonstrates compound tasks within methods
- **Resource Management**: Wood, stone, and food collection and consumption
- **Turn-based Simulation**: 20-turn game loop with passive effects and environment changes
- **Win/Lose Conditions**: Survival goals with health and hunger management

#### The Survival Scenario:
You control an NPC that must survive in the wilderness by:
- Managing hunger (increases each turn, eating reduces it)
- Maintaining health (damaged by starvation and enemies)
- Gathering resources (wood, stone, food)
- Building shelter for safety
- Crafting weapons for hunting
- Responding to threats (enemies at night)
- Adapting to day/night cycles

The AI uses HTN planning to autonomously decide the best course of action each turn based on priorities:
1. **Emergency** - Flee from danger if threatened or critically injured
2. **Night** - Seek shelter and rest when night falls
3. **Hunger** - Hunt or fish when hunger is high
4. **Building** - Construct shelter when resources allow
5. **Exploration** - Explore and craft when all needs are met

This example showcases the power of HTN planning for game AI, where complex behaviors emerge from simple task definitions and preconditions.

## Example Output

When you run the complete example, you'll see:
- Initial world state display
- Turn-by-turn decision making
- Plan generation and execution
- State changes and resource tracking
- Environmental events (day/night, enemy encounters)
- Win/lose conditions

```
=== Complete HTN Example: Survival Game AI ===
Starting simulation...

📊 Current State:
  Health: 100
  Hunger: 60
  Wood: 0
  Stone: 0
  ...

--- Turn 1 ---
Plan: NormalDay -> Explore, CraftWeapon
Executing plan:
  → Exploring the area
  ...
```

## Understanding HTN Planning

These examples demonstrate key HTN concepts:

- **Domain**: Container for the root task and planning rules
- **Tasks**: Primitive (executable actions) and Compound (decompose into subtasks)
- **Methods**: Different ways to accomplish a compound task, selected by preconditions
- **World State**: Current state of the world, used for decision making
- **Planner**: Generates a plan (sequence of primitive tasks) from the current state
- **Preconditions**: Conditions that must be true for a task/method to be applicable
- **Operators**: Functions that execute primitive tasks and modify world state

## AOT Compatibility

All examples are fully compatible with NativeAOT compilation:

```bash
dotnet publish -c Release -r linux-x64
./bin/Release/net8.0/linux-x64/publish/HTNLib.Example
```

The published binary will be a self-contained native executable with fast startup and low memory usage.
