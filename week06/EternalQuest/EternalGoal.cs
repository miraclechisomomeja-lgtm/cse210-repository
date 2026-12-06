// An eternal goal can be recorded repeatedly
public class EternalGoal : Goal
{
    // Constructor initializes the information inherited from Goal
    public EternalGoal(string name, string description, int points)
        : base(name, description, points)
    {
    }

    // Records an event for the eternal goal
    public override void RecordEvent()
    {
        // No completion status needs to change
        // The GoalManager awards points whenever this is recorded
    }

    // Eternal goals are never considered complete
    public override bool IsComplete()
    {
        return false;
    }

    // Creates a text representation for saving this goal
    public override string GetStringRepresentation()
    {
        return $"EternalGoal|{GetName()}|{GetDescription()}|{GetPoints()}";
    }
}