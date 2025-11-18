using HTNLib;

namespace HTNLib.Example;

public static class CompleteExample
{
    public static void Run()
    {
        Console.WriteLine("=== Complete HTN Example: Survival Game AI ===");
        Console.WriteLine("This example demonstrates a sophisticated NPC AI that must survive");
        Console.WriteLine("by managing hunger, safety, and resources using HTN planning.\n");

        var game = new SurvivalGameSimulation();
        game.RunSimulation();
    }
}

public sealed class SurvivalGameSimulation
{
    private readonly Domain _domain;
    private readonly HTNPlanner _planner;
    private WorldState _worldState;
    private int _turnCount;
    private const int MaxTurns = 20;

    public SurvivalGameSimulation()
    {
        _domain = CreateSurvivalDomain();
        _planner = new HTNPlanner(_domain);
        _worldState = CreateInitialWorldState();
        _turnCount = 0;
    }

    private static WorldState CreateInitialWorldState()
    {
        var state = new WorldState();
        
        state.SetState("health", 100);
        state.SetState("hunger", 60);
        state.SetState("hasWeapon", false);
        state.SetState("hasFood", false);
        state.SetState("hasShelter", false);
        state.SetState("isNight", false);
        state.SetState("enemyNearby", false);
        state.SetState("atHome", false);
        state.SetState("atForest", false);
        state.SetState("atRiver", false);
        state.SetState("wood", 0);
        state.SetState("stone", 0);
        state.SetState("foodCount", 0);
        state.SetState("isDangerous", false);
        
        return state;
    }

    private static Domain CreateSurvivalDomain()
    {
        var domain = new Domain();
        
        var surviveTask = new CompoundTask("Survive");
        surviveTask.AddMethod(CreateEmergencyMethod());
        surviveTask.AddMethod(CreateNightSurvivalMethod());
        surviveTask.AddMethod(CreateHungryMethod());
        surviveTask.AddMethod(CreateBuildShelterMethod());
        surviveTask.AddMethod(CreateNormalDayMethod());
        
        domain.SetRootTask(surviveTask);
        
        return domain;
    }

    private static Method CreateEmergencyMethod()
    {
        var method = new Method("EmergencyResponse")
        {
            Precondition = state => 
                state.GetState<int>("health") < 30 || 
                (state.GetState<bool>("enemyNearby") && !state.GetState<bool>("hasWeapon"))
        };

        method.AddSubtask(CreateFleeTask());
        method.AddSubtask(CreateHideTask());
        method.AddSubtask(CreateHealTask());

        return method;
    }

    private static Method CreateNightSurvivalMethod()
    {
        var method = new Method("NightSurvival")
        {
            Precondition = state => 
                state.GetState<bool>("isNight") && 
                !state.GetState<bool>("hasShelter")
        };

        method.AddSubtask(CreateGatherWoodTask());
        method.AddSubtask(CreateBuildCampfireTask());
        method.AddSubtask(CreateRestTask());

        return method;
    }

    private static Method CreateHungryMethod()
    {
        var method = new Method("FindFood")
        {
            Precondition = state => state.GetState<int>("hunger") > 70
        };

        var gatherFoodTask = new CompoundTask("GatherFood");
        
        var huntMethod = new Method("Hunt")
        {
            Precondition = state => state.GetState<bool>("hasWeapon")
        };
        huntMethod.AddSubtask(CreateMoveToForestTask());
        huntMethod.AddSubtask(CreateHuntAnimalTask());
        huntMethod.AddSubtask(CreateReturnHomeTask());
        huntMethod.AddSubtask(CreateEatTask());
        
        var fishMethod = new Method("Fish")
        {
            Precondition = state => !state.GetState<bool>("hasWeapon")
        };
        fishMethod.AddSubtask(CreateMoveToRiverTask());
        fishMethod.AddSubtask(CreateFishTask());
        fishMethod.AddSubtask(CreateReturnHomeTask());
        fishMethod.AddSubtask(CreateEatTask());
        
        gatherFoodTask.AddMethod(huntMethod);
        gatherFoodTask.AddMethod(fishMethod);
        
        method.AddSubtask(gatherFoodTask);

        return method;
    }

    private static Method CreateBuildShelterMethod()
    {
        var method = new Method("BuildShelter")
        {
            Precondition = state => 
                !state.GetState<bool>("hasShelter") && 
                !state.GetState<bool>("isNight") &&
                state.GetState<int>("hunger") < 50
        };

        method.AddSubtask(CreateGatherResourcesTask());
        method.AddSubtask(CreateConstructShelterTask());

        return method;
    }

    private static Method CreateNormalDayMethod()
    {
        var method = new Method("NormalDay")
        {
            Precondition = state => 
                !state.GetState<bool>("isNight") &&
                state.GetState<int>("hunger") < 70 &&
                state.GetState<int>("health") >= 30
        };

        method.AddSubtask(CreateExploreTask());
        method.AddSubtask(CreateCraftWeaponTask());

        return method;
    }

    private static PrimitiveTask CreateFleeTask()
    {
        return new PrimitiveTask("Flee")
        {
            Precondition = state => state.GetState<bool>("enemyNearby"),
            Operator = state =>
            {
                Console.WriteLine("  → Fleeing from danger!");
                state.SetState("enemyNearby", false);
                state.SetState("isDangerous", false);
                state.SetState("atForest", false);
            }
        };
    }

    private static PrimitiveTask CreateHideTask()
    {
        return new PrimitiveTask("Hide")
        {
            Operator = state =>
            {
                Console.WriteLine("  → Hiding in safe location");
                state.SetState("atHome", true);
            }
        };
    }

    private static PrimitiveTask CreateHealTask()
    {
        return new PrimitiveTask("Heal")
        {
            Precondition = state => state.GetState<int>("health") < 100,
            Operator = state =>
            {
                var health = state.GetState<int>("health");
                var newHealth = Math.Min(100, health + 40);
                Console.WriteLine($"  → Healing (Health: {health} → {newHealth})");
                state.SetState("health", newHealth);
            }
        };
    }

    private static PrimitiveTask CreateGatherWoodTask()
    {
        return new PrimitiveTask("GatherWood")
        {
            Operator = state =>
            {
                var wood = state.GetState<int>("wood");
                var gathered = 5;
                Console.WriteLine($"  → Gathering wood (Wood: {wood} → {wood + gathered})");
                state.SetState("wood", wood + gathered);
            }
        };
    }

    private static PrimitiveTask CreateBuildCampfireTask()
    {
        return new PrimitiveTask("BuildCampfire")
        {
            Precondition = state => state.GetState<int>("wood") >= 3,
            Operator = state =>
            {
                var wood = state.GetState<int>("wood");
                Console.WriteLine($"  → Building campfire (Wood: {wood} → {wood - 3})");
                state.SetState("wood", wood - 3);
                state.SetState("hasShelter", true);
            }
        };
    }

    private static PrimitiveTask CreateRestTask()
    {
        return new PrimitiveTask("Rest")
        {
            Operator = state =>
            {
                var health = state.GetState<int>("health");
                var newHealth = Math.Min(100, health + 20);
                Console.WriteLine($"  → Resting through the night (Health: {health} → {newHealth})");
                state.SetState("health", newHealth);
            }
        };
    }

    private static PrimitiveTask CreateMoveToForestTask()
    {
        return new PrimitiveTask("MoveToForest")
        {
            Precondition = state => !state.GetState<bool>("atForest"),
            Operator = state =>
            {
                Console.WriteLine("  → Moving to forest");
                state.SetState("atForest", true);
                state.SetState("atHome", false);
                state.SetState("atRiver", false);
            }
        };
    }

    private static PrimitiveTask CreateHuntAnimalTask()
    {
        return new PrimitiveTask("HuntAnimal")
        {
            Precondition = state => 
                state.GetState<bool>("atForest") && 
                state.GetState<bool>("hasWeapon"),
            Operator = state =>
            {
                var foodCount = state.GetState<int>("foodCount");
                Console.WriteLine($"  → Hunting animal (Food: {foodCount} → {foodCount + 3})");
                state.SetState("foodCount", foodCount + 3);
                state.SetState("hasFood", true);
            }
        };
    }

    private static PrimitiveTask CreateMoveToRiverTask()
    {
        return new PrimitiveTask("MoveToRiver")
        {
            Precondition = state => !state.GetState<bool>("atRiver"),
            Operator = state =>
            {
                Console.WriteLine("  → Moving to river");
                state.SetState("atRiver", true);
                state.SetState("atHome", false);
                state.SetState("atForest", false);
            }
        };
    }

    private static PrimitiveTask CreateFishTask()
    {
        return new PrimitiveTask("Fish")
        {
            Precondition = state => state.GetState<bool>("atRiver"),
            Operator = state =>
            {
                var foodCount = state.GetState<int>("foodCount");
                Console.WriteLine($"  → Fishing in river (Food: {foodCount} → {foodCount + 2})");
                state.SetState("foodCount", foodCount + 2);
                state.SetState("hasFood", true);
            }
        };
    }

    private static PrimitiveTask CreateReturnHomeTask()
    {
        return new PrimitiveTask("ReturnHome")
        {
            Precondition = state => !state.GetState<bool>("atHome"),
            Operator = state =>
            {
                Console.WriteLine("  → Returning home");
                state.SetState("atHome", true);
                state.SetState("atForest", false);
                state.SetState("atRiver", false);
            }
        };
    }

    private static PrimitiveTask CreateEatTask()
    {
        return new PrimitiveTask("Eat")
        {
            Precondition = state => state.GetState<int>("foodCount") > 0,
            Operator = state =>
            {
                var hunger = state.GetState<int>("hunger");
                var foodCount = state.GetState<int>("foodCount");
                var newHunger = Math.Max(0, hunger - 40);
                Console.WriteLine($"  → Eating food (Hunger: {hunger} → {newHunger}, Food: {foodCount} → {foodCount - 1})");
                state.SetState("hunger", newHunger);
                state.SetState("foodCount", foodCount - 1);
                if (foodCount - 1 == 0)
                {
                    state.SetState("hasFood", false);
                }
            }
        };
    }

    private static CompoundTask CreateGatherResourcesTask()
    {
        var task = new CompoundTask("GatherResources");
        
        var method = new Method("GatherBuildingMaterials");
        method.AddSubtask(CreateMoveToForestTask());
        method.AddSubtask(CreateCollectWoodTask());
        method.AddSubtask(CreateCollectStoneTask());
        method.AddSubtask(CreateReturnHomeTask());
        
        task.AddMethod(method);
        return task;
    }

    private static PrimitiveTask CreateCollectWoodTask()
    {
        return new PrimitiveTask("CollectWood")
        {
            Precondition = state => state.GetState<bool>("atForest"),
            Operator = state =>
            {
                var wood = state.GetState<int>("wood");
                Console.WriteLine($"  → Collecting wood (Wood: {wood} → {wood + 10})");
                state.SetState("wood", wood + 10);
            }
        };
    }

    private static PrimitiveTask CreateCollectStoneTask()
    {
        return new PrimitiveTask("CollectStone")
        {
            Precondition = state => state.GetState<bool>("atForest"),
            Operator = state =>
            {
                var stone = state.GetState<int>("stone");
                Console.WriteLine($"  → Collecting stone (Stone: {stone} → {stone + 5})");
                state.SetState("stone", stone + 5);
            }
        };
    }

    private static PrimitiveTask CreateConstructShelterTask()
    {
        return new PrimitiveTask("ConstructShelter")
        {
            Precondition = state => 
                state.GetState<int>("wood") >= 10 && 
                state.GetState<int>("stone") >= 5,
            Operator = state =>
            {
                var wood = state.GetState<int>("wood");
                var stone = state.GetState<int>("stone");
                Console.WriteLine($"  → Constructing shelter (Wood: {wood} → {wood - 10}, Stone: {stone} → {stone - 5})");
                state.SetState("wood", wood - 10);
                state.SetState("stone", stone - 5);
                state.SetState("hasShelter", true);
            }
        };
    }

    private static PrimitiveTask CreateExploreTask()
    {
        return new PrimitiveTask("Explore")
        {
            Operator = state =>
            {
                Console.WriteLine("  → Exploring the area");
                var wood = state.GetState<int>("wood");
                state.SetState("wood", wood + 2);
            }
        };
    }

    private static PrimitiveTask CreateCraftWeaponTask()
    {
        return new PrimitiveTask("CraftWeapon")
        {
            Precondition = state => 
                !state.GetState<bool>("hasWeapon") && 
                state.GetState<int>("wood") >= 5 &&
                state.GetState<int>("stone") >= 2,
            Operator = state =>
            {
                var wood = state.GetState<int>("wood");
                var stone = state.GetState<int>("stone");
                Console.WriteLine($"  → Crafting weapon (Wood: {wood} → {wood - 5}, Stone: {stone} → {stone - 2})");
                state.SetState("wood", wood - 5);
                state.SetState("stone", stone - 2);
                state.SetState("hasWeapon", true);
            }
        };
    }

    public void RunSimulation()
    {
        Console.WriteLine("Starting simulation...\n");
        PrintWorldState();

        while (_turnCount < MaxTurns && IsAlive())
        {
            _turnCount++;
            Console.WriteLine($"\n--- Turn {_turnCount} ---");
            
            SimulateEnvironmentChanges();
            
            var plan = _planner.CreatePlan(_worldState);
            
            if (plan != null && plan.Tasks.Count > 0)
            {
                Console.WriteLine($"Plan: {plan}");
                ExecutePlan(plan);
            }
            else
            {
                Console.WriteLine("No valid plan found. Waiting...");
            }
            
            ApplyPassiveEffects();
            PrintWorldState();
            
            if (HasWon())
            {
                Console.WriteLine("\n🎉 Victory! You have built a shelter and survived!");
                break;
            }
        }

        if (!IsAlive())
        {
            Console.WriteLine("\n💀 Game Over! You did not survive.");
        }
        else if (_turnCount >= MaxTurns)
        {
            Console.WriteLine($"\n⏰ Simulation ended after {MaxTurns} turns.");
        }

        Console.WriteLine("\n=== Final Statistics ===");
        PrintWorldState();
    }

    private void SimulateEnvironmentChanges()
    {
        if (_turnCount % 5 == 0)
        {
            var isNight = _worldState.GetState<bool>("isNight");
            _worldState.SetState("isNight", !isNight);
            Console.WriteLine(isNight ? "☀️  Dawn breaks..." : "🌙 Night falls...");
        }

        if (_turnCount % 7 == 0 && !_worldState.GetState<bool>("hasWeapon"))
        {
            _worldState.SetState("enemyNearby", true);
            Console.WriteLine("⚠️  Enemy spotted nearby!");
        }

        if (_turnCount == 3)
        {
            _worldState.SetState("hunger", 75);
            Console.WriteLine("😰 Getting very hungry...");
        }
    }

    private void ApplyPassiveEffects()
    {
        var hunger = _worldState.GetState<int>("hunger");
        _worldState.SetState("hunger", Math.Min(100, hunger + 5));
        
        if (hunger > 90)
        {
            var health = _worldState.GetState<int>("health");
            var newHealth = Math.Max(0, health - 10);
            _worldState.SetState("health", newHealth);
            Console.WriteLine($"  ⚠️  Starving! Health decreased to {newHealth}");
        }
    }

    private void ExecutePlan(Plan plan)
    {
        Console.WriteLine("\nExecuting plan:");
        foreach (var task in plan.Tasks)
        {
            if (task is PrimitiveTask primitiveTask)
            {
                if (primitiveTask.CheckPrecondition(_worldState))
                {
                    primitiveTask.Execute(_worldState);
                }
                else
                {
                    Console.WriteLine($"  ✗ Cannot execute {task.Name} (precondition not met)");
                }
            }
        }
    }

    private bool IsAlive()
    {
        return _worldState.GetState<int>("health") > 0;
    }

    private bool HasWon()
    {
        return _worldState.GetState<bool>("hasShelter") && 
               _worldState.GetState<int>("hunger") < 50 &&
               _worldState.GetState<int>("health") >= 50;
    }

    private void PrintWorldState()
    {
        Console.WriteLine("\n📊 Current State:");
        Console.WriteLine($"  Health: {_worldState.GetState<int>("health")}");
        Console.WriteLine($"  Hunger: {_worldState.GetState<int>("hunger")}");
        Console.WriteLine($"  Wood: {_worldState.GetState<int>("wood")}");
        Console.WriteLine($"  Stone: {_worldState.GetState<int>("stone")}");
        Console.WriteLine($"  Food: {_worldState.GetState<int>("foodCount")}");
        Console.WriteLine($"  Has Weapon: {_worldState.GetState<bool>("hasWeapon")}");
        Console.WriteLine($"  Has Shelter: {_worldState.GetState<bool>("hasShelter")}");
        Console.WriteLine($"  Night: {_worldState.GetState<bool>("isNight")}");
        Console.WriteLine($"  Enemy Nearby: {_worldState.GetState<bool>("enemyNearby")}");
    }
}
