using System;

// Base class holding everything shared by all activities.
// It is abstract because the calculation methods have no
// general implementation; each derived class supplies its own.
public abstract class Activity
{
    // Private member variables (encapsulation)
    private DateTime _date;
    private int _minutes;

    public Activity(DateTime date, int minutes)
    {
        _date = date;
        _minutes = minutes;
    }

    // Protected so derived classes can read the length of the
    // activity without being able to change it
    protected int GetMinutes()
    {
        return _minutes;
    }

    // Declared but not implemented here; overridden in each derived class
    public abstract double GetDistance(); // in km
    public abstract double GetSpeed();    // in kph
    public abstract double GetPace();     // in minutes per km

    // Builds the summary string using the methods above.
    // GetType().Name gives "Running", "Cycling" or "Swimming",
    // so this works for every derived class without overriding.
    public virtual string GetSummary()
    {
        return $"{_date:dd MMM yyyy} {GetType().Name} ({_minutes} min): " +
               $"Distance {GetDistance():0.0} km, " +
               $"Speed: {GetSpeed():0.0} kph, " +
               $"Pace: {GetPace():0.00} min per km";
    }
}
