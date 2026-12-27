using System;

public class Program
{
    public static void Main()
    {
        // Roll the dice
        Random dice = new Random();

        int roll1 = dice.Next(1, 7);
        int roll2 = dice.Next(1, 7);
        int roll3 = dice.Next(1, 7);
        int total = roll1 + roll2 + roll3;

        // Display the roll and total
        Console.WriteLine($"Dice roll: {roll1} + {roll2} + {roll3} = {total}");

        // Award a bonus for doubles or triples
        if ((roll1 == roll2) || (roll2 == roll3) || (roll1 == roll3))
        {
            if ((roll1 == roll2) && (roll2 == roll3))
            {
                Console.WriteLine("You rolled triples! +6 bonus to total!");
                total += 6;
            }
            else
            {
                Console.WriteLine("You rolled doubles! +2 bonus to total!");
                total += 2;
            }
        }

        //Final code for prizes and more fun
        if (total >= 16) {
        Console.WriteLine("You won a brand new car!");
        }
        else if (total >= 10) {
        Console.WriteLine("You won a brand new phone!");
        }
        else if (total == 7) {
        Console.WriteLine("You won a new set of gel pens!");
        }
        else {
        Console.WriteLine("You didn't win much... Take this sandwich");
        }
    }
}