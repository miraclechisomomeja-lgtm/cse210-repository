// A checklist goal must be completed a certain number of times
public class ChecklistGoal : Goal
{
    // Tracks how many times the goal has been completed
    private int _amountCompleted;

    // The number of completions required
    private int _target;

    // Extra points awarded when the target is reached
    private int _bonus;

    // Constructor initializes the checklist goal
    public ChecklistGoal(string name, string description, int points,
        int target, int bonus)
        : base(name, description, points)
    {
        // A new checklist goal starts with zero completions
        _amountCompleted = 0;

        _target = target;
        _bonus = bonus;
    }

    // Records one completion of the checklist goal
    public override void RecordEvent()
    {
        // Increase the completion count by one
        _amountCompleted++;
    }

    // Checks whether the target has been reached
    public override bool IsComplete()
    {
        return _amountCompleted >= _target;
    }

    // Creates a text representation for saving this goal
    public override string GetStringRepresentation()
    {
        return $"ChecklistGoal|{GetName()}|{GetDescription()}|{GetPoints()}|{_amountCompleted}|{_target}|{_bonus}";
    }

    // Displays the goal details along with its completion progress
    public override string GetDetailsString()
    {
        // Set the checkbox based on the completion status
        string status = "[ ]";

        if (IsComplete())
        {
            status = "[X]";
        }

        // Include the number of completions and the target
        return $"{status} {GetName()} ({GetDescription()}) -- Completed {_amountCompleted}/{_target} times";
    }

    // Returns the bonus points for completing the checklist target
    public int GetBonus()
    {
        return _bonus;
    }
}