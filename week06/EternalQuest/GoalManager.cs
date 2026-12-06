using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

// Manages all goals, the player's score, and player levels
public class GoalManager
{
    // Stores all goals, regardless of their type
    private List<Goal> _goals;

    // Stores the player's total points
    private int _score;

    // Constructor initializes the goal list and score
    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    // Determines the player's level based on their total score
    public string GetPlayerLevel()
    {
        if (_score >= 1500)
        {
            return "Level 4 - Champion";
        }
        else if (_score >= 1000)
        {
            return "Level 3 - Expert";
        }
        else if (_score >= 500)
        {
            return "Level 2 - Achiever";
        }
        else
        {
            return "Level 1 - Beginner";
        }
    }

    // Displays a falling stars celebration when the player levels up
    public void ShowLevelUpCelebration(string level)
    {
        Console.WriteLine();

        // Make the stars fall gradually
        for (int i = 0; i < 6; i++)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;

            // Move each star further across the screen
            Console.WriteLine(new string(' ', i * 2) + "*");

            // Pause before displaying the next star
            Thread.Sleep(250);
        }

        // Restore the normal console colour
        Console.ResetColor();

        // Display the congratulatory message
        Console.WriteLine();
        Console.WriteLine("********************************");
        Console.WriteLine("       CONGRATULATIONS!");
        Console.WriteLine("********************************");
        Console.WriteLine($"     You reached {level}!");
        Console.WriteLine("********************************");
    }

    // Displays the names of all goals with their list numbers
    public void ListGoalNames()
    {
        Console.WriteLine("\nThe goals are:");

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetName()}");
        }
    }

    // Displays all goals with their completion status and details
    public void ListGoalDetails()
    {
        Console.WriteLine("\nYour goals are:");

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    // Creates a new goal based on the player's choice
    public void CreateGoal()
    {
        Console.WriteLine("\nThe types of goals are:");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");

        Console.Write("\nWhich type of goal would you like to create? ");
        string choice = Console.ReadLine();

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine();

        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine();

        Console.Write("What is the amount of points associated with this goal? ");
        int points = int.Parse(Console.ReadLine());

        if (choice == "1")
        {
            Goal goal = new SimpleGoal(name, description, points);
            _goals.Add(goal);
        }
        else if (choice == "2")
        {
            Goal goal = new EternalGoal(name, description, points);
            _goals.Add(goal);
        }
        else if (choice == "3")
        {
            Console.Write("How many times does this goal need to be accomplished? ");
            int target = int.Parse(Console.ReadLine());

            Console.Write("What is the bonus for accomplishing it that many times? ");
            int bonus = int.Parse(Console.ReadLine());

            Goal goal = new ChecklistGoal(name, description, points, target, bonus);
            _goals.Add(goal);
        }
        else
        {
            Console.WriteLine("Invalid goal type.");
            return;
        }

        Console.WriteLine("\nGoal created successfully!");
    }

    // Records an event for a selected goal and awards points
    public void RecordEvent()
    {
        // Check whether any goals exist
        if (_goals.Count == 0)
        {
            Console.WriteLine("You have no goals to record.");
            return;
        }

        ListGoalNames();

        Console.Write("\nWhich goal did you accomplish? ");
        int choice = int.Parse(Console.ReadLine());

        int index = choice - 1;

        if (index < 0 || index >= _goals.Count)
        {
            Console.WriteLine("Invalid goal number.");
            return;
        }

        Goal goal = _goals[index];

        if (goal.IsComplete())
        {
            Console.WriteLine("This goal has already been completed.");
            return;
        }

        // Remember the player's level before earning points
        string previousLevel = GetPlayerLevel();

        // Record the goal event
        goal.RecordEvent();

        // Award the regular goal points
        _score += goal.GetPoints();

        Console.WriteLine($"Congratulations! You earned {goal.GetPoints()} points.");

        // Check whether a checklist goal has just reached its target
        if (goal is ChecklistGoal && goal.IsComplete())
        {
            ChecklistGoal checklist = (ChecklistGoal)goal;

            _score += checklist.GetBonus();

            Console.WriteLine($"Congratulations! You also earned {checklist.GetBonus()} bonus points!");
        }

        // Check whether the player has reached a new level
        string currentLevel = GetPlayerLevel();

        if (currentLevel != previousLevel)
        {
            Console.WriteLine($"\nLevel up! You are now {currentLevel}.");
        }
    }

    // Saves the player's score and goals to a file
    public void SaveGoals()
    {
        Console.Write("\nWhat is the filename for the goal file? ");
        string filename = Console.ReadLine();

        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine(_score);

            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }

        Console.WriteLine("\nGoals saved successfully!");
    }

    // Loads the player's score and goals from a file
    public void LoadGoals()
    {
        Console.Write("\nWhat is the filename for the goal file? ");
        string filename = Console.ReadLine();

        if (!File.Exists(filename))
        {
            Console.WriteLine("\nFile not found.");
            return;
        }

        _goals.Clear();

        string[] lines = File.ReadAllLines(filename);

        _score = int.Parse(lines[0]);

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split('|');

            if (parts[0] == "SimpleGoal")
            {
                Goal goal = new SimpleGoal(
                    parts[1],
                    parts[2],
                    int.Parse(parts[3]));

                if (bool.Parse(parts[4]))
                {
                    goal.RecordEvent();
                }

                _goals.Add(goal);
            }
            else if (parts[0] == "EternalGoal")
            {
                Goal goal = new EternalGoal(
                    parts[1],
                    parts[2],
                    int.Parse(parts[3]));

                _goals.Add(goal);
            }
            else if (parts[0] == "ChecklistGoal")
            {
                Goal goal = new ChecklistGoal(
                    parts[1],
                    parts[2],
                    int.Parse(parts[3]),
                    int.Parse(parts[5]),
                    int.Parse(parts[6]));

                int completed = int.Parse(parts[4]);

                for (int j = 0; j < completed; j++)
                {
                    goal.RecordEvent();
                }

                _goals.Add(goal);
            }
        }

        Console.WriteLine("\nGoals loaded successfully!");
    }

    // Starts the Eternal Quest program
    public void Start()
    {
        string choice = "";

        while (choice != "6")
        {
            Console.WriteLine("\nEternal Quest Program");
            Console.WriteLine($"You have {_score} points.");

            // Display the player's current level
            Console.WriteLine($"Player Level: {GetPlayerLevel()}");

            Console.WriteLine("\nMenu Options:");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Save Goals");
            Console.WriteLine("4. Load Goals");
            Console.WriteLine("5. Record Event");
            Console.WriteLine("6. Quit");

            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine();

            if (choice == "1")
            {
                CreateGoal();
            }
            else if (choice == "2")
            {
                ListGoalDetails();
            }
            else if (choice == "3")
            {
                SaveGoals();
            }
            else if (choice == "4")
            {
                LoadGoals();
            }
            else if (choice == "5")
            {
                RecordEvent();
            }
            else if (choice == "6")
            {
                Console.WriteLine("\nThank you for playing Eternal Quest!");
            }
            else
            {
                Console.WriteLine("\nInvalid choice. Please try again.");
            }
        }
    }
}



