// A simple goal can be completed only once
public class SimpleGoal : Goal
{
    // Tracks whether the goal has been completed
    private bool _isComplete;

    // Constructor initializes the goal information
    public SimpleGoal(string name, string description, int points)
        : base(name, description, points)
    {
        // A new simple goal starts as incomplete
        _isComplete = false;
    }

    // Records the completion of this simple goal
    public override void RecordEvent()
    {
        // Mark the goal as complete
        _isComplete = true;
    }

    // Checks whether this goal has been completed
    public override bool IsComplete()
    {
        return _isComplete;
    }

    // Creates a text representation for saving this goal
    public override string GetStringRepresentation()
    {
        return $"SimpleGoal|{GetName()}|{GetDescription()}|{GetPoints()}|{_isComplete}";
    }
}