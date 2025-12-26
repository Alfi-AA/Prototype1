using System.Collections.Generic;
using System.Linq;

public enum QuestState { Inactive, Active, Completed, Rewarded}

[System.Serializable]
public class QuestInstance
{
    public QuestData data;
    public QuestState state = QuestState.Inactive;
    public List<ObjectiveRuntime> objectives;

    public QuestInstance(QuestData data)
    {
        this.data = data;
        this.objectives = data.objectives.Select(o => new ObjectiveRuntime(o)).ToList();
        this.state = QuestState.Inactive;
    }

    public bool IsCompleted()
    {
        return objectives.All(o => o.IsCompleted);
    }
}

[System.Serializable]
public class ObjectiveRuntime
{
    public ObjectiveData template;
    public int currentAmount;
    public bool IsCompleted => currentAmount >= template.requiredAmount;

    public ObjectiveRuntime(ObjectiveData data)
    {
        template = data;
        currentAmount = 0;
    }
}
