namespace HTNLib;

public sealed class HTNPlanner
{
    private readonly Domain _domain;

    public HTNPlanner(Domain domain)
    {
        _domain = domain ?? throw new ArgumentNullException(nameof(domain));
    }

    public Plan? CreatePlan(IWorldState worldState)
    {
        if (worldState is null)
        {
            throw new ArgumentNullException(nameof(worldState));
        }

        var rootTask = _domain.GetRootTask();
        if (rootTask is null)
        {
            return null;
        }

        var plan = new Plan();
        var taskList = new List<ITask> { rootTask };
        var workingState = worldState.Clone();

        if (DecomposeTasks(taskList, workingState, plan))
        {
            return plan;
        }

        return null;
    }

    private bool DecomposeTasks(List<ITask> tasks, IWorldState state, Plan plan)
    {
        while (tasks.Count > 0)
        {
            var currentTask = tasks[0];
            tasks.RemoveAt(0);

            if (currentTask is PrimitiveTask primitiveTask)
            {
                if (!primitiveTask.CheckPrecondition(state))
                {
                    return false;
                }

                plan.AddTask(primitiveTask);
                primitiveTask.Execute(state);
            }
            else if (currentTask is CompoundTask compoundTask)
            {
                var methodApplied = false;

                foreach (var method in compoundTask.Methods)
                {
                    if (!method.CheckPrecondition(state))
                    {
                        continue;
                    }

                    var stateCopy = state.Clone();
                    var newTaskList = new List<ITask>(method.Subtasks);
                    newTaskList.AddRange(tasks);

                    if (DecomposeTasks(newTaskList, stateCopy, plan))
                    {
                        foreach (var kvp in GetStateDifferences(state, stateCopy))
                        {
                            state.SetState(kvp.Key, kvp.Value);
                        }
                        return true;
                    }

                    methodApplied = true;
                    break;
                }

                if (!methodApplied)
                {
                    return false;
                }
            }
        }

        return true;
    }

    private Dictionary<string, object> GetStateDifferences(IWorldState original, IWorldState modified)
    {
        var differences = new Dictionary<string, object>();
        
        if (modified is WorldState modifiedWorldState && original is WorldState originalWorldState)
        {
            var modifiedDict = GetStateDictionary(modifiedWorldState);
            var originalDict = GetStateDictionary(originalWorldState);

            foreach (var kvp in modifiedDict)
            {
                if (!originalDict.TryGetValue(kvp.Key, out var originalValue) || 
                    !Equals(originalValue, kvp.Value))
                {
                    differences[kvp.Key] = kvp.Value;
                }
            }
        }

        return differences;
    }

    private Dictionary<string, object> GetStateDictionary(WorldState state)
    {
        var dict = new Dictionary<string, object>();
        var stateStr = state.ToString();
        
        if (!string.IsNullOrEmpty(stateStr))
        {
            var pairs = stateStr.Split(", ");
            foreach (var pair in pairs)
            {
                var parts = pair.Split('=');
                if (parts.Length == 2)
                {
                    dict[parts[0]] = parts[1];
                }
            }
        }

        return dict;
    }
}
