
// ========================================
// ETERNAL QUEST PROGRAM
// ========================================

// Entry point of the Eternal Quest program
class Program
{
    static void Main(string[] args)
    {
        // Create a GoalManager object to manage goals and player information
        GoalManager manager = new GoalManager();

        // Start the Eternal Quest program
        // The manager handles goal creation, scoring, and saving/loading

        // CREATIVE ENHANCEMENT:
        // The program includes a player level system.
        // Players advance through Beginner, Achiever, Expert, and Champion
        // as they earn points.

        // A falling stars celebration appears whenever a player reaches
        // a new level, making the goal-tracking experience more engaging.

        manager.Start();
    }
}