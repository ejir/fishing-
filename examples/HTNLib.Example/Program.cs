using HTNLib;

Console.WriteLine("=== HTN Library Example ===\n");

// Example 1: Simple Task Planning
Console.WriteLine("Example 1: Simple Task Planning");
Console.WriteLine("--------------------------------");
SimpleTaskExample();
Console.WriteLine();

// Example 2: Compound Task with Methods
Console.WriteLine("Example 2: Compound Task with Methods");
Console.WriteLine("--------------------------------------");
CompoundTaskExample();
Console.WriteLine();

// Example 3: Complex Game AI Scenario
Console.WriteLine("Example 3: Complex Game AI - Combat Scenario");
Console.WriteLine("--------------------------------------------");
GameAIExample();
Console.WriteLine();

// Example 4: Resource Gathering AI
Console.WriteLine("Example 4: Resource Gathering AI");
Console.WriteLine("---------------------------------");
ResourceGatheringExample();
Console.WriteLine();

// Example 5: Complete Survival Game Example
Console.WriteLine("\n" + new string('=', 70));
HTNLib.Example.CompleteExample.Run();
Console.WriteLine(new string('=', 70));

Console.WriteLine("\n=== All examples completed ===");

static void SimpleTaskExample()
{
    var domain = new Domain();
    
    var greetTask = new PrimitiveTask("Greet")
    {
        Operator = state =>
        {
            Console.WriteLine("  Action: Greeting the user");
            state.SetState("greeted", true);
        }
    };
    
    domain.SetRootTask(greetTask);
    
    var planner = new HTNPlanner(domain);
    var worldState = new WorldState();
    
    var plan = planner.CreatePlan(worldState);
    
    if (plan != null)
    {
        Console.WriteLine($"Generated Plan: {plan}");
        ExecutePlan(plan, worldState);
    }
}

static void CompoundTaskExample()
{
    var domain = new Domain();
    
    var checkWeather = new PrimitiveTask("CheckWeather")
    {
        Operator = state =>
        {
            Console.WriteLine("  Action: Checking the weather");
            state.SetState("weatherChecked", true);
        }
    };
    
    var bringUmbrella = new PrimitiveTask("BringUmbrella")
    {
        Precondition = state => state.GetState<bool>("isRaining"),
        Operator = state =>
        {
            Console.WriteLine("  Action: Bringing an umbrella (it's raining!)");
            state.SetState("hasUmbrella", true);
        }
    };
    
    var goOutside = new PrimitiveTask("GoOutside")
    {
        Operator = state =>
        {
            Console.WriteLine("  Action: Going outside");
            state.SetState("isOutside", true);
        }
    };
    
    var rainyMethod = new Method("RainyDayMethod")
    {
        Precondition = state => state.GetState<bool>("isRaining")
    };
    rainyMethod.AddSubtask(checkWeather);
    rainyMethod.AddSubtask(bringUmbrella);
    rainyMethod.AddSubtask(goOutside);
    
    var sunnyMethod = new Method("SunnyDayMethod")
    {
        Precondition = state => !state.GetState<bool>("isRaining")
    };
    sunnyMethod.AddSubtask(checkWeather);
    sunnyMethod.AddSubtask(goOutside);
    
    var leaveHouseTask = new CompoundTask("LeaveHouse");
    leaveHouseTask.AddMethod(rainyMethod);
    leaveHouseTask.AddMethod(sunnyMethod);
    
    domain.SetRootTask(leaveHouseTask);
    
    var planner = new HTNPlanner(domain);
    var worldState = new WorldState();
    worldState.SetState("isRaining", true);
    
    Console.WriteLine("Weather: Rainy");
    var plan = planner.CreatePlan(worldState);
    
    if (plan != null)
    {
        Console.WriteLine($"Generated Plan: {plan}");
        ExecutePlan(plan, worldState);
    }
}

static void GameAIExample()
{
    var domain = new Domain();
    
    var findCover = new PrimitiveTask("FindCover")
    {
        Precondition = state => state.GetState<int>("health") < 50,
        Operator = state =>
        {
            Console.WriteLine("  Action: Finding cover (low health)");
            state.SetState("inCover", true);
        }
    };
    
    var heal = new PrimitiveTask("Heal")
    {
        Precondition = state => state.GetState<bool>("inCover") && state.GetState<int>("health") < 100,
        Operator = state =>
        {
            var currentHealth = state.GetState<int>("health");
            var newHealth = Math.Min(100, currentHealth + 30);
            Console.WriteLine($"  Action: Healing (health: {currentHealth} -> {newHealth})");
            state.SetState("health", newHealth);
        }
    };
    
    var reloadWeapon = new PrimitiveTask("ReloadWeapon")
    {
        Precondition = state => state.GetState<int>("ammo") < 10,
        Operator = state =>
        {
            Console.WriteLine("  Action: Reloading weapon");
            state.SetState("ammo", 30);
        }
    };
    
    var attackEnemy = new PrimitiveTask("AttackEnemy")
    {
        Precondition = state => state.GetState<int>("ammo") > 0 && state.GetState<int>("health") >= 50,
        Operator = state =>
        {
            var ammo = state.GetState<int>("ammo");
            Console.WriteLine($"  Action: Attacking enemy (ammo: {ammo} -> {ammo - 5})");
            state.SetState("ammo", ammo - 5);
            state.SetState("enemyDefeated", true);
        }
    };
    
    var lowHealthMethod = new Method("LowHealthRecovery")
    {
        Precondition = state => state.GetState<int>("health") < 50
    };
    lowHealthMethod.AddSubtask(findCover);
    lowHealthMethod.AddSubtask(heal);
    lowHealthMethod.AddSubtask(reloadWeapon);
    lowHealthMethod.AddSubtask(attackEnemy);
    
    var normalCombatMethod = new Method("NormalCombat")
    {
        Precondition = state => state.GetState<int>("health") >= 50
    };
    normalCombatMethod.AddSubtask(reloadWeapon);
    normalCombatMethod.AddSubtask(attackEnemy);
    
    var combatTask = new CompoundTask("EngageInCombat");
    combatTask.AddMethod(lowHealthMethod);
    combatTask.AddMethod(normalCombatMethod);
    
    domain.SetRootTask(combatTask);
    
    var planner = new HTNPlanner(domain);
    var worldState = new WorldState();
    worldState.SetState("health", 30);
    worldState.SetState("ammo", 5);
    worldState.SetState("inCover", false);
    
    Console.WriteLine($"Initial State: Health={worldState.GetState<int>("health")}, Ammo={worldState.GetState<int>("ammo")}");
    
    var plan = planner.CreatePlan(worldState);
    
    if (plan != null)
    {
        Console.WriteLine($"Generated Plan: {plan}");
        ExecutePlan(plan, worldState);
        Console.WriteLine($"Final State: Health={worldState.GetState<int>("health")}, Ammo={worldState.GetState<int>("ammo")}");
    }
}

static void ResourceGatheringExample()
{
    var domain = new Domain();
    
    var moveToTree = new PrimitiveTask("MoveToTree")
    {
        Precondition = state => !state.GetState<bool>("atTree"),
        Operator = state =>
        {
            Console.WriteLine("  Action: Moving to tree");
            state.SetState("atTree", true);
        }
    };
    
    var chopWood = new PrimitiveTask("ChopWood")
    {
        Precondition = state => state.GetState<bool>("atTree") && state.GetState<bool>("hasTool"),
        Operator = state =>
        {
            var wood = state.GetState<int>("wood");
            Console.WriteLine($"  Action: Chopping wood (wood: {wood} -> {wood + 10})");
            state.SetState("wood", wood + 10);
        }
    };
    
    var getTool = new PrimitiveTask("GetTool")
    {
        Precondition = state => !state.GetState<bool>("hasTool"),
        Operator = state =>
        {
            Console.WriteLine("  Action: Getting axe from inventory");
            state.SetState("hasTool", true);
        }
    };
    
    var returnToBase = new PrimitiveTask("ReturnToBase")
    {
        Precondition = state => state.GetState<int>("wood") >= 10,
        Operator = state =>
        {
            Console.WriteLine("  Action: Returning to base with resources");
            state.SetState("atBase", true);
        }
    };
    
    var gatherWoodMethod = new Method("GatherWoodMethod");
    gatherWoodMethod.AddSubtask(getTool);
    gatherWoodMethod.AddSubtask(moveToTree);
    gatherWoodMethod.AddSubtask(chopWood);
    gatherWoodMethod.AddSubtask(returnToBase);
    
    var gatherResourcesTask = new CompoundTask("GatherResources");
    gatherResourcesTask.AddMethod(gatherWoodMethod);
    
    domain.SetRootTask(gatherResourcesTask);
    
    var planner = new HTNPlanner(domain);
    var worldState = new WorldState();
    worldState.SetState("atTree", false);
    worldState.SetState("hasTool", false);
    worldState.SetState("wood", 0);
    worldState.SetState("atBase", false);
    
    Console.WriteLine($"Initial State: Wood={worldState.GetState<int>("wood")}, HasTool={worldState.GetState<bool>("hasTool")}");
    
    var plan = planner.CreatePlan(worldState);
    
    if (plan != null)
    {
        Console.WriteLine($"Generated Plan: {plan}");
        ExecutePlan(plan, worldState);
        Console.WriteLine($"Final State: Wood={worldState.GetState<int>("wood")}, AtBase={worldState.GetState<bool>("atBase")}");
    }
}

static void ExecutePlan(Plan plan, IWorldState state)
{
    Console.WriteLine("\nExecuting plan:");
    foreach (var task in plan.Tasks)
    {
        if (task.CheckPrecondition(state))
        {
            task.Execute(state);
        }
        else
        {
            Console.WriteLine($"  Failed: {task.Name} (precondition not met)");
        }
    }
}
