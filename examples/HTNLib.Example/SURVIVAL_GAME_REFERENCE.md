# Survival Game Example - Quick Reference

## Game Mechanics

### Resources
| Resource | Source | Usage |
|----------|--------|-------|
| Wood | Forest exploration/gathering | Shelter (10), Weapon (5), Campfire (3) |
| Stone | Forest gathering | Shelter (5), Weapon (2) |
| Food | Hunting (3) or Fishing (2) | Eating reduces hunger by 40 |

### Locations
- **Home**: Safe base for crafting and resting
- **Forest**: Gather wood, stone, hunt animals
- **River**: Catch fish

### Status Effects
- **Hunger**: Increases by 5 each turn
  - Above 90: Lose 10 health per turn (starvation)
- **Health**: Depleted by starvation
  - Reaches 0: Game over
- **Day/Night**: Cycles every 5 turns
- **Enemies**: Appear every 7 turns if no weapon

## AI Decision Priority

The AI evaluates methods in this order:

1. **Emergency Response** (health < 30 OR enemy nearby without weapon)
   - Flee → Hide → Heal
   
2. **Night Survival** (night AND no shelter)
   - Gather Wood → Build Campfire → Rest
   
3. **Find Food** (hunger > 70)
   - WITH weapon: Move to Forest → Hunt → Return → Eat
   - WITHOUT weapon: Move to River → Fish → Return → Eat
   
4. **Build Shelter** (no shelter AND day AND hunger < 50)
   - Gather Resources (Forest → Collect Wood → Collect Stone → Return) → Construct Shelter
   
5. **Normal Day** (day AND hunger < 70 AND health >= 30)
   - Explore → Craft Weapon (if have 5 wood + 2 stone)

## Task Preconditions

### Movement Tasks
- `MoveToForest`: not at forest
- `MoveToRiver`: not at river
- `ReturnHome`: not at home

### Combat Tasks
- `Flee`: enemy nearby
- `HuntAnimal`: at forest AND has weapon

### Crafting Tasks
- `CraftWeapon`: no weapon AND wood >= 5 AND stone >= 2
- `BuildCampfire`: wood >= 3
- `ConstructShelter`: wood >= 10 AND stone >= 5

### Survival Tasks
- `Heal`: health < 100
- `Eat`: food count > 0
- `Fish`: at river

## Win/Lose Conditions

### Victory 🎉
- Has shelter AND
- Hunger < 50 AND
- Health >= 50

### Game Over 💀
- Health reaches 0

### Time Limit ⏰
- Simulation ends after 20 turns

## Strategy Tips

### Early Game (Turns 1-5)
- Explore to gather wood (2 per turn)
- Prioritize crafting weapon (5 wood + 2 stone)
- Watch hunger level

### Mid Game (Turns 6-15)
- Gather resources for shelter
- Hunt with weapon for efficient food
- Build shelter before night

### Late Game (Turns 16-20)
- Maintain health and hunger
- Stay in shelter at night
- Respond to threats quickly

## Example Scenarios

### Scenario 1: Peaceful Builder
```
Turn 1: Explore (+2 wood)
Turn 2: Explore (+2 wood)
Turn 3: Gather Resources (Forest: +10 wood, +5 stone)
Turn 4: Construct Shelter (-10 wood, -5 stone)
Turn 5: Hunt and Eat
Result: Victory!
```

### Scenario 2: Emergency Response
```
Turn 1: Explore
Turn 3: Hunger = 75 → Fish → Eat
Turn 7: Enemy appears → Flee → Hide → Heal
Turn 8: Build shelter for safety
Result: Survived!
```

### Scenario 3: Night Fall
```
Turn 5: Night falls without shelter
→ Gather Wood → Build Campfire → Rest
Turn 6: Dawn breaks, continue normal activities
```

## Customization Ideas

### Difficulty Adjustments
- Increase hunger rate (change +5 to +10)
- More frequent enemies (change % 7 to % 5)
- Higher resource costs for crafting
- Reduce starting health

### New Features to Add
- Weather system (rain prevents fire)
- Tool durability (weapons break)
- Multiple resource nodes
- Seasonal changes
- Companion AI

### Learning Exercises
1. Add a "thirst" mechanic requiring water
2. Implement tool crafting (axe, fishing rod)
3. Add multiple enemy types
4. Create a "rest" action that skips time
5. Implement inventory weight limits

## Code Structure

### Key Classes
- `CompleteExample`: Entry point
- `SurvivalGameSimulation`: Main simulation logic

### Key Methods
- `CreateSurvivalDomain()`: Defines all tasks and methods
- `RunSimulation()`: Turn-based game loop
- `SimulateEnvironmentChanges()`: Dynamic world events
- `ExecutePlan()`: Runs generated plans

### Task Creation Pattern
```csharp
private static PrimitiveTask CreateTaskName()
{
    return new PrimitiveTask("TaskName")
    {
        Precondition = state => /* conditions */,
        Operator = state =>
        {
            // Execute action
            // Modify state
        }
    };
}
```

## Debugging Tips

### Understanding Plans
Watch the console output to see:
- Which method was selected
- Which tasks are in the plan
- Which preconditions passed/failed
- How state changes after execution

### Common Issues
1. **No plan generated**: Check preconditions, may need resources
2. **Task fails to execute**: Precondition changed between planning and execution
3. **Stuck in loop**: Passive effects may override task effects

### State Tracking
The state display shows:
- ✅ Boolean values (true/false)
- 📊 Numeric values (health, hunger, resources)
- 📍 Location flags (atHome, atForest, atRiver)

## Performance Notes

- **Planning Time**: < 1ms per turn (20-30 tasks evaluated)
- **Memory**: Minimal allocation (reuses WorldState)
- **AOT Compatible**: Zero reflection, fully trimmable
- **Turn Budget**: Can run thousands of turns per second

Perfect for real-time games where planning must be fast!
