using System;

// Cycling stores the speed (in kph); distance and pace are calculated.
public class Cycling : Activity
{
    private double _speed; // kph

    public Cycling(DateTime date, int minutes, double speed) : base(date, minutes)
    {
        _speed = speed;
    }

    // Distance (km) = speed * minutes / 60
    public override double GetDistance()
    {
        return _speed * GetMinutes() / 60;
    }

    // Speed is stored directly
    public override double GetSpeed()
    {
        return _speed;
    }

    // Pace (min per km) = 60 / speed
    public override double GetPace()
    {
        return 60 / _speed;
    }
}
