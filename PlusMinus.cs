// Copyright (C) 2025 Alexander Myron
using System;

class PlusMinus
{
    static void Main(String[] args)
    {
        // Displays instrucations
        Console.WriteLine("Welcome to PlusMinus, you try to guess a random number with 4 digits 1-6 within 10 attemps.");
        Console.WriteLine("You also get hints:");
        Console.WriteLine("+: you guessed a number correctly in the right place");
        Console.WriteLine("-: you guessed a number correctly in the wrong place");
        Console.WriteLine("Nothing is printed for incorrect digits");

        // Sets up variables
        string[] list = MakeNumList(4);
        string inputNum = "";

        // Main gameloop with 10 attempts
        for (int i = 0; i < 10; i++)
        {
            // Loops to check for valid user input
            bool invalidInput = true;
            while (invalidInput)
            {
                Console.Write("Please guess the random number: ");
                inputNum = Console.ReadLine();
                invalidInput = ValidInput(inputNum);
            }

            // Determines if user input and the randomly generated number are the same
            if (NumsAreSame(list, inputNum))
            {
                Console.WriteLine("Congrats, you guessed the number!");
                Environment.Exit(0);
            }
            else
            {
                GenerateHint(list, inputNum);
            }
        }

        Console.WriteLine("Sorry you failed to guess it in 10 attempts.");

    }

    // Returns a string with a random number 1-6
    static string RandNum()
    {
        Random rn = new Random();
        return rn.Next(1, 7).ToString();
    }

    // Returns a list of random numbers 1-6 with the given length
    static string[] MakeNumList(int length)
    {
        string[] NumList = new string[length];
        for (int i = 0; i < length; i++)
        {
            NumList[i] = RandNum();
        }

        return NumList;
    }

    // Returns a bool regarding if the user input a valid value
    static bool ValidInput(string input)
    {
        bool invalidInput = true;

        if (input.Length == 4)
        {
            invalidInput = false;
        }

        if (invalidInput)
        {
            Console.WriteLine("You put is invalid, please enter 4 characters");
        }

        return invalidInput;
    }

    // Returns a bool with if the user input is the same as the random number or not
    static bool NumsAreSame(string[] list, string input)
    {
        string randNum = "";
        foreach (string s in list)
        {
            randNum += s;
        }

        return randNum == input;
    }

    // Creates and prints a hint for the user based on their input's accuracy
    static void GenerateHint(string[] list, string input)
    {
        // Sets up needed variables for hint generation
        // rand represents if each random digit was already covered
        // in represents if each input digit was already covered
        string hint = "";
        bool rand1 = false, in1 = false;
        bool rand2 = false, in2 = false;
        bool rand3 = false, in3 = false;
        bool rand4 = false, in4 = false;

        // Determines if and how many plus symbols are in the hint
        PlusChecks(list, 0, input.Substring(0, 1), ref hint, ref rand1, ref in1);
        PlusChecks(list, 1, input.Substring(1, 1), ref hint, ref rand2, ref in2);
        PlusChecks(list, 2, input.Substring(2, 1), ref hint, ref rand3, ref in3);
        PlusChecks(list, 3, input.Substring(3), ref hint, ref rand4, ref in4);

        // Determines if and how many minus symbols are in the hint
        MinusChecks(list, 1, 2, 3, input.Substring(0, 1),
            ref hint, ref rand2, ref rand3, ref rand4, ref in1);
        MinusChecks(list, 0, 2, 3, input.Substring(1, 1),
            ref hint, ref rand1, ref rand3, ref rand4, ref in2);
        MinusChecks(list, 0, 1, 3, input.Substring(2, 1),
        ref hint, ref rand1, ref rand2, ref rand4, ref in3);
        MinusChecks(list, 0, 1, 2, input.Substring(3, 1),
            ref hint, ref rand1, ref rand2, ref rand3, ref in4);

        // Displays the hint for the user
        Console.WriteLine("Hint: " + hint);
        
    }

    // Determines if a plus is needed in the hint based on the given values and sets ref variables accordingly
    static void PlusChecks(string[] list, int listIndex, string inputSubstring,
        ref string hint, ref bool randCheck, ref bool inCheck)
    {
        if (list[listIndex] == inputSubstring)
        {
            hint += "+";
            randCheck = true;
            inCheck = true;
        }
    }

    // Determines if a minus is needed in the hint based on the given values and sets ref variables accordingly
    static void MinusChecks(string[] list, int listIndex1, int listIndex2, int listIndex3, string inputSubstring,
        ref string hint, ref bool randCheck1, ref bool randCheck2, ref bool randCheck3, ref bool inCheck)
    {
        if (!inCheck) {
            if (!randCheck1 && list[listIndex1] == inputSubstring)
            {
                hint += "-";
                randCheck1 = true;
                inCheck = true;
            }
            else if (!randCheck2 && list[listIndex2] == inputSubstring)
            {
                hint += "-";
                randCheck2 = true;
                inCheck = true;
            }
            else if (!randCheck3 && list[listIndex3] == inputSubstring)
            {
                hint += "-";
                randCheck3 = true;
                inCheck = true;
            }
        }
    }
}
