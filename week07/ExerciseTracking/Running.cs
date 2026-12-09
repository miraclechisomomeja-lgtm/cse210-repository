using System;

// Running stores the distance (in km); speed and pace are calculated.
public class Running : Activity
{
    private double _distance; // km

    public Running(DateTime date, int minutes, double distance) : base(date, minutes)
    {
        _distance = distance;
    }

    // Distance is stored directly
    public override double GetDistance()
    {
        return _distance;
    }

    // Speed (kph) = (distance / minutes) * 60
    public override double GetSpeed()
    {
        return GetDistance() / GetMinutes() * 60;
    }

    // Pace (min per km) = minutes / distance
    public override double GetPace()
    {
        return GetMinutes() / GetDistance();
    }
}
