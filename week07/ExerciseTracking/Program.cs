using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // One list holds all activity types (polymorphism):
        // each item is an Activity, but the actual object is
        // a Running, Cycling or Swimming instance.
        List<Activity> activities = new List<Activity>
        {
            new Running(new DateTime(2022, 11, 3), 30, 4.8),   // 30 min, 4.8 km
            new Cycling(new DateTime(2022, 11, 4), 45, 20.0),  // 45 min, 20 kph
            new Swimming(new DateTime(2022, 11, 5), 40, 30)    // 40 min, 30 laps
        };

        // GetSummary is called the same way on every item, but each
        // object uses its own overridden calculation methods.
        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}
