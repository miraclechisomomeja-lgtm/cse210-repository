// Abstract parent class for all types of goals
public abstract class Goal
{
    // Private attributes shared by all goal types
    private string _shortName;
    private string _description;
    private int _points;

    // Constructor initializes the common information for every goal
    public Goal(string name, string description, int points)
    {
        _shortName = name;
        _description = description;
        _points = points;
    }

    // Returns the short name of the goal
    public string GetName()
    {
        return _shortName;
    }

    // Returns the description of the goal
    public string GetDescription()
    {
        return _description;
    }

    // Returns the points awarded for recording the goal
    public int GetPoints()
    {
        return _points;
    }

    // Records an event for the goal
    public abstract void RecordEvent();

    // Checks whether the goal has been completed
    public abstract bool IsComplete();

    // Returns a string representation for saving the goal
    public abstract string GetStringRepresentation();

    // Returns the goal's checkbox, name, and description
    public virtual string GetDetailsString()
    {
        // Assume the goal is not complete
        string status = "[ ]";

        // Change the checkbox if the goal is complete
        if (IsComplete())
        {
            status = "[X]";
        }

        // Return the formatted goal details
        return $"{status} {_shortName} ({_description})";
    }
}