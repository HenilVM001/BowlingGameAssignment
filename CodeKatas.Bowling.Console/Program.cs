using System;
using CodeKatas.Bowling.Core.Interfaces;
using CodeKatas.Bowling.Core.Services;

namespace CodeKatas.Bowling.Console
{
    class Program
    {
        static void Main(string[] args)
        {
            IBowlingGame game = new BowlingGame();

            System.Console.WriteLine("Welcome to the Bowling Game!");
            System.Console.WriteLine("Enter the number of pins knocked down for each roll (0–10).");
            System.Console.WriteLine("Type 'q' anytime to stop.\n");

            int rollNumber = 1;
            while (true)
            {
                System.Console.Write($"Roll {rollNumber}: ");
                string input = System.Console.ReadLine();

                if (input?.ToLower() == "q")
                {
                    break;
                }

                if (int.TryParse(input, out int pins))
                {
                    if (pins >= 0 && pins <= 10)
                    {
                        game.Roll(pins);
                        rollNumber++;
                    }
                    else
                    {
                        System.Console.WriteLine("Invalid number of pins. Please enter a value between 0 and 10.");
                    }
                }
                else
                {
                    System.Console.WriteLine("Invalid input. Please enter a number between 0 and 10, or 'q' to quit.");
                }
            }

            System.Console.WriteLine($"\nFinal Score: {game.GetScore()}");
        }
    }
}
