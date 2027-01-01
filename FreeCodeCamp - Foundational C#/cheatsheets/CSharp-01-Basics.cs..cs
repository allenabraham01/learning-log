// =====================================================
// C# CHEATSHEET
// Reference only: nothing here runs unless you call it.
// =====================================================
using System;

#pragma warning disable CS0219   // unused variables are fine in a cheatsheet

static class CSharpCheatsheet
{
    // ---------- OUTPUT ----------
    static void Output()
    {
        Console.WriteLine("Hi");    // print + new line
        Console.Write("Hi");        // print, stay on line

        // Escapes: \n new line   \t tab   \\ backslash   \" quote
    }

    // ---------- INPUT ----------
    static void Input()
    {
        Console.Write("Name? ");
        string name = Console.ReadLine();   // ALWAYS returns a string
    }

    // ---------- TYPES AND VARIABLES ----------
    static void Variables()
    {
        string food = "pizza";   // text, double quotes
        char grade = 'A';        // one character, single quotes
        int slices = 3;          // whole number
        decimal price = 9.99m;   // decimal needs m
        double temp = 98.6;      // decimal point, no m = double
        bool isHungry = false;   // true / false

        string city;             // declare
        city = "Reading";        // assign
        slices = 5;              // reassign (same type only)

        var color = "blue";      // type inferred (string), then fixed

        // Naming: camelCase, descriptive, full words (firstName, totalPrice)
    }

    // ---------- STRINGS ----------
    static void Strings()
    {
        string name = "Alex";

        Console.WriteLine("Hi " + name);            // concatenation
        Console.WriteLine($"Hi {name}");            // interpolation (needs $)
        Console.WriteLine("42" + "1");              // 421  (42 + 1 is 43)

        Console.WriteLine(name.ToUpper());          // ALEX
        Console.WriteLine(name.ToLower());          // alex
        Console.WriteLine(name.Replace("A", "E"));  // Elex
        Console.WriteLine(name.Length);             // 4 (no parentheses)
        Console.WriteLine(new string('-', 20));     // 20 dashes
    }

    // ---------- MATH ----------
    static void Maths()
    {
        // +  -  *  /  %          % = remainder
        int remainder = 10 % 3;           // 1
        int whole = 7 / 2;                // 3   (int / int drops decimals)
        decimal exact = 7m / 2m;          // 3.5
        int ordered = (2 + 3) * 4;        // 20  (brackets, then * /, then + -)

        int x = 10;
        x += 5;                           // same for -=  *=  /=
        x++;                              // add 1
        x--;                              // subtract 1
        Console.WriteLine(x++);           // use value, then add
        Console.WriteLine(++x);           // add, then use value
    }

    // ---------- CONVERTING TYPES ----------
    static void Converting()
    {
        // string -> number (non-numbers throw an error)
        int age = Convert.ToInt32("42");             // or int.Parse("42")
        decimal bill = Convert.ToDecimal("19.99");   // or decimal.Parse
        double avg = Convert.ToDouble("87.5");       // or double.Parse

        int years = Convert.ToInt32(Console.ReadLine());   // numeric input

        // number -> string
        string s = Convert.ToString(42);

        // number -> number
        int cut = (int)19.99m;                // 19   (cast drops decimals)
        int rounded = Convert.ToInt32(19.99m);// 20   (rounds)
        decimal half = (decimal)7 / 2;        // 3.5

        // Formatting output
        Console.WriteLine($"{bill:C}");       // currency, e.g. £19.99
        Console.WriteLine($"{avg:F1}");       // 1 decimal place
    }

    // ---------- DECISIONS ----------
    static void Decisions(int total, int age, bool hasTicket,
                          bool isWeekend, bool isHoliday)
    {
        // ==  !=  >  <  >=  <=    compare -> true/false  (= assigns)
        // &&  AND    ||  OR    !  NOT

        if (total >= 16)              // checked top down, first match wins
        {
            Console.WriteLine("Car");
        }
        else if (total >= 10)         // optional, as many as needed
        {
            Console.WriteLine("Laptop");
        }
        else                          // optional, must be last
        {
            Console.WriteLine("Kitten");
        }

        if (age >= 18 && hasTicket) { }     // both true
        if (isWeekend || isHoliday) { }     // at least one true
        if (!hasTicket) { }                 // flips true/false
        // Use (brackets) to group conditions; ifs can be nested
    }

    // ---------- SWITCH ----------
    // Use when checking ONE value against exact options
    static void Switch(string day)
    {
        switch (day)
        {
            case "Monday":
                Console.WriteLine("Back to work");
                break;                 // required: exits the switch
            case "Saturday":           // stacked cases share code
            case "Sunday":
                Console.WriteLine("Weekend");
                break;
            default:                   // no match (optional)
                Console.WriteLine("Weekday");
                break;
        }
    }

    // ---------- RANDOM NUMBERS ----------
    static void RandomNumbers()
    {
        Random dice = new Random();
        int roll = dice.Next(1, 7);   // 1 to 6 (top number excluded)
        int days = dice.Next(12);     // 0 to 11
    }
}