using System;

// Swimming stores the number of laps; distance, speed and pace are calculated.
// One lap in the pool is 50 meters.
public class Swimming : Activity
{
    private int _laps;

    public Swimming(DateTime date, int minutes, int laps) : base(date, minutes)
    {
        _laps = laps;
    }

    // Distance (km) = laps * 50 / 1000
    public override double GetDistance()
    {
        return _laps * 50.0 / 1000;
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
