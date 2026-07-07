namespace part3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // solve Task 1 - Absolute Difference
            {
                Console.WriteLine("The absolute difference calculator");

                Console.Write("enter the first num: ");
                double firstValue = Convert.ToDouble(Console.ReadLine());

                Console.Write("enter the next num ");
                double secondValue = Convert.ToDouble(Console.ReadLine());

                double rawDifference = firstValue - secondValue;
                double positiveDifference = Math.Abs(rawDifference);

                Console.WriteLine($"The absolute difference between the two nums is: {positiveDifference}");
            }
        }

    }
}
//////////////////////////////////////////////////////////////////////////////////////////////
// solve Task 2 - Power & Root Explorer


class Program
{
    public Program()
    {
    }

    static void Main()
    {
        Console.WriteLine(" Power & Root Explorer ");

        Console.Write("Enter a num: ");
        double inputNumber = Convert.ToDouble(Console.ReadLine());

        double squaredValue = Math.Pow(inputNumber, 2);
        double squareRootValue = Math.Sqrt(inputNumber);

        Console.WriteLine($"The square of {inputNumber} is: {squaredValue}");
        Console.WriteLine($"The square root of {inputNumber} is: {squareRootValue}");
    }
}
////////////////////////////////////////////////////////////////////////////
///solve Task 3 - Name Formatter
///
internal class Program3
{
    public Program3()
    {
    }

    static void Main()
    {



        Console.WriteLine("Name Formatter ");

        Console.Write("Enter your full name: ");
        string fullName = Console.ReadLine()!;

        string upperName = fullName.ToUpper();
        string lowerName = fullName.ToLower();
        int nameLength = fullName.Length;

        Console.WriteLine("Uppercase: {upperName}");
        Console.WriteLine("Lowercase: {lowerName}");
        Console.WriteLine("Character count: {nameLength}");
    }

    public override bool Equals(object? obj)
    {
        return base.Equals(obj);
    }

    public override int GetHashCode()
    {
        return base.GetHashCode();
    }

    public override string? ToString()
    {
        return base.ToString();
    }
}
//////////////////////////////////////////////////////////////////////////////////
///solve Task 4 - Subscription End Date
///

class Program4
{
    static void Main()
    {
        Console.WriteLine("=== Free Trial End Date Calculator ===");

        Console.Write("Enter the number of free trial days: ");
        int trialDays = Convert.ToInt32(Console.ReadLine());

        DateTime startDate = DateTime.Today;
        DateTime endDate = startDate.AddDays(trialDays);

        Console.WriteLine($"Today's date: {startDate.ToString("yyyy-MM-dd")}");
        Console.WriteLine($"Your free trial ends on: {endDate.ToString("yyyy-MM-dd")}");
    }
}
////////////////////////////////////////////////////////////////////////
///solve Task 5 - Grade Rounding System
///

class Program5
{
    static void Main()
    {
        Console.WriteLine(" Grade Rounding System ");

        Console.Write("Enter your raw exam score (e.g. 89.5 ");
        double rawScore = Convert.ToDouble(Console.ReadLine());

        double roundedScore = Math.Round(rawScore, 0);

        Console.WriteLine($"Rounded score: {roundedScore}");

        if (roundedScore >= 60)
        {
            Console.WriteLine("Result: Pass");
        }
        else
        {
            Console.WriteLine("Result: Fail");
        }
    }
}
///////////////////////////////////////////////////////
/// solve Task 6 - Password Strength Checker
/// 

class Program6
{
    static void Main()
    {
        Console.WriteLine(" Password Strength Checker ");

        Console.Write("Enter your password: ");
        string enteredPassword = Console.ReadLine()!;

        bool isLongEnough = enteredPassword.Length >= 8;
        bool containsForbiddenWord = enteredPassword.ToLower().Contains("password");

        if (isLongEnough && !containsForbiddenWord)
        {
            Console.WriteLine("Result: Strong");
        }
        else if (!isLongEnough && containsForbiddenWord)
        {
            Console.WriteLine("Result: Weak - Reason: too short and contains the word 'password'");
        }
        else if (!isLongEnough)
        {
            Console.WriteLine("Result: Weak - Reason: less than 8 characters");
        }
        else
        {
            Console.WriteLine("Result: Weak - Reason: contains the word 'password'");
        }
    }
}
/////////////////////////////////////////////////////////////
///solve Task 7 - Clean Name Comparator
///using System;

class Program7
{
    static void Main()
    {
        Console.WriteLine("=== Clean Name Comparator ===");

        Console.Write("Enter the name (first time): ");
        string firstEntry = Console.ReadLine()!;

        Console.Write("Enter the same name again: ");
        string secondEntry = Console.ReadLine()!;

        string cleanedFirst = firstEntry.Trim().ToUpper();
        string cleanedSecond = secondEntry.Trim().ToUpper();

        if (cleanedFirst == cleanedSecond)
        {
            Console.WriteLine("Result: Match");
        }
        else
        {
            Console.WriteLine("Result: No Match");
        }
    }
}
/////////////////////////////////////////////////////////////////////////////////////////
/// solve Task 8 - Membership Expiry Checker
/// 

class Program8
{
    static void Main()
    {
        Console.WriteLine("-- Membership Expiry Checker -- ");

        Console.Write("Enter the membership start date (e.g. 2026-01-10): ");
        string startDateText = Console.ReadLine()!;

        Console.Write("Enter the number of valid membership days: ");
        int validDays = Convert.ToInt32(Console.ReadLine()!);

        try
        {
            DateTime membershipStart = DateTime.Parse(startDateText);
            DateTime membershipExpiry = membershipStart.AddDays(validDays);

            if (membershipExpiry >= DateTime.Today)
            {
                Console.WriteLine($"Status: Active - expires on {membershipExpiry.ToString("yyyy-MM-dd")}");
            }
            else
            {
                Console.WriteLine($"Status: Expired - expired on {membershipExpiry.ToString("yyyy-MM-dd")}");
            }
        }
        catch (FormatException)
        {
            Console.WriteLine("Sorry, the date format you entered is invalid.");
        }
    }
}
///////////////////////////////////////////////////////////////////////
/// solve Task 9 - Round Up / Round Down Explorer
/// 

class Program9
{
    static void Main()
    {
        Console.WriteLine(" Round Nearest / Up / Down Explorer ");

        Console.Write("Enter a decimal number: ");
        double decimalNumber = Convert.ToDouble(Console.ReadLine());

        // Rounds to the nearest whole number - covered in class;
        double nearestRounded = Math.Round(decimalNumber);

        // Always rounds up - Math.Ceiling (researched, not covered in class);
        double roundedUp = Math.Ceiling(decimalNumber);

        // Always rounds down - Math.Floor (researched, not covered in class);
        double roundedDown = Math.Floor(decimalNumber);

        Console.WriteLine($"Original number: {decimalNumber}");
        Console.WriteLine($"Rounded to nearest whole number (Math.Round): {nearestRounded}");
        Console.WriteLine($"Always rounded up (Math.Ceiling): {roundedUp}");
        Console.WriteLine($"Always rounded down (Math.Floor): {roundedDown}");
    }
}
/////////////////////////////////////////////////////
///solve Task 10 - Word Position Finder
///using System;

class Program10
{
    static void Main()
    {
        Console.WriteLine(" Word Position Finder ");

        Console.Write("Enter a full sentence: ");
        string sentence = Console.ReadLine()!;

        Console.Write("Enter the word you want to search for: ");
        string searchWord = Console.ReadLine()!;

        if (!sentence.Contains(searchWord))
        {
            Console.WriteLine("The word was not found in the sentence.");
        }
        else
        {
            // IndexOf and LastIndexOf were not covered in class - researched
            // because they return the actual position, not just true/false
            int firstPosition = sentence.IndexOf(searchWord);
            int lastPosition = sentence.LastIndexOf(searchWord);

            Console.WriteLine($"First occurrence at position: {firstPosition}");
            Console.WriteLine($"Last occurrence at position: {lastPosition}");
        }
    }
}

/////////////////////////////////////////////////////
///solve Task 11 - One-Time Password (OTP) Generator
///
class Program11
{
    static void Main()
    {
        Console.WriteLine(" (OTP) Verification Simulator ");

        // Random was not covered in class - researched to generate a number within a range
        Random randomGenerator = new Random();
        int generatedCode = randomGenerator.Next(1000, 10000); // 10000 is exclusive, so range is really 1000-9999

        Console.WriteLine($"Your verification code has been sent: {generatedCode}");

        int remainingAttempts = 3;
        bool isVerified = false;

        while (remainingAttempts > 0 && !isVerified)
        {
            Console.Write($"Enter the code you received (attempts left: {remainingAttempts}): ");
            string userInput = Console.ReadLine()!;

            try
            {
                int enteredCode = Convert.ToInt32(userInput);

                if (enteredCode == generatedCode)
                {
                    isVerified = true;
                    Console.WriteLine("Verified - the code matched successfully!");
                }
                else
                {
                    remainingAttempts--;
                    Console.WriteLine("Incorrect code, please try again.");
                }
            }
            catch (FormatException)
            {
                remainingAttempts--;
                Console.WriteLine("Please enter digits only.");
            }
        }

        if (!isVerified)
        {
            Console.WriteLine("Verification Failed - no attempts remaining.");
        }
    }
}
/////////////////////////////////////////////////////////////////////////////////////
///solve Task 12 - Birthday Insights
///using System;

class Program12
{
    static void Main()
    {
        Console.WriteLine(" Birthday Insights ");

        Console.Write("Enter your date of birth (e.g. 2000-05-14): ");
        string birthDateText = Console.ReadLine()!;

        try
        {
            DateTime birthDate = DateTime.Parse(birthDateText);
            DateTime today = DateTime.Today;

            int calculatedAge = today.Year - birthDate.Year;

            // If this year's birthday hasn't happened yet, subtract one year;
            bool birthdayNotHappenedYet = (today.Month < birthDate.Month) ||
                                           (today.Month == birthDate.Month && today.Day < birthDate.Day);

            if (birthdayNotHappenedYet)
            {
                calculatedAge = calculatedAge - 1;
            }

            // DayOfWeek was not covered in class - researched to get the weekday;
            DayOfWeek birthWeekday = birthDate.DayOfWeek;

            Console.WriteLine($"Your current age: {calculatedAge} years");
            Console.WriteLine($"You were born on a: {birthWeekday}");
        }
        catch (FormatException)
        {
            Console.WriteLine("Sorry, that date format is invalid. Try something like 2000-05-14.");
        }
    }
}
///////////////////////////////////////////////////////////////////////////////////////////
///add file for part 5 solution 
/////
///task1 
///

class Program20
{
    static void Main20()
    {
        Console.WriteLine("-- Fixed Grades Array --");

        int[] studentGrades = new int[5];

        for (int gradeIndex = 0; gradeIndex < studentGrades.Length; gradeIndex++)
        {
            Console.Write("Enter grade {gradeIndex + 1}: ");
            studentGrades[gradeIndex] = Convert.ToInt32(Console.ReadLine());
        }

        Console.WriteLine("\nHere are all the grades you entered:");
        foreach (int singleGrade in studentGrades)
        {
            Console.WriteLine(singleGrade);
        }
    }
}///////////////////////////////////////////////
//solve task 2
class Program21
{
    static void Main21()
    {
        Console.WriteLine("-- Dynamic To-Do List --");

        List<string> toDoItems = new List<string>();

        for (int taskCounter = 1; taskCounter <= 5; taskCounter++)
        {
            Console.Write("Enter task #{taskCounter}: ");
            string taskEntry = Console.ReadLine()!;
            toDoItems.Add(taskEntry);
        }

        Console.WriteLine("\nYour to-do list:");
        int displayNumber = 1;
        foreach (string toDoItem in toDoItems)
        {
            Console.WriteLine("{displayNumber}. {toDoItem}");
            displayNumber++;
        }
    }
}//////////////////////////////////////////////
///solve task3 

class Program22
{
    static void Main22()
    {
        Console.WriteLine("=== Browsing History Stack ===");

        Stack<string> browsingHistory = new Stack<string>();

        for (int visitCounter = 1; visitCounter <= 3; visitCounter++)
        {
            Console.Write($"Enter website URL #{visitCounter}: ");
            string visitedUrl = Console.ReadLine()!;
            browsingHistory.Push(visitedUrl);
        }

        Console.WriteLine("\nPressing the back button...");
        string previousPage = browsingHistory.Pop();
        Console.WriteLine($"You landed back on: {previousPage}");
    }
}/////////////////////////////////////
//solve task4

class Program23
{
    static void Main23()
    {
        Console.WriteLine("-- Customer Service Queue --");

        Queue<string> customerLine = new Queue<string>();

        for (int customerCounter = 1; customerCounter <= 3; customerCounter++)
        {
            Console.Write("Enter customer #{customerCounter}'s name: ");
            string customerName = Console.ReadLine()!;
            customerLine.Enqueue(customerName);
        }

        Console.WriteLine("\nCalling the next customer...");
        string servedCustomer = customerLine.Dequeue();
        Console.WriteLine("Now serving: {servedCustomer}");
    }
}//////////////////////////////////////////////////////////////////
//solve task5 


class Program24
{
    static void Main24()
    {
        Console.WriteLine("-- Array Grade Range --");

        int[] examGrades = new int[5];

        for (int gradeIndex = 0; gradeIndex < examGrades.Length; gradeIndex++)
        {
            Console.Write("Enter grade {gradeIndex + 1}: ");
            examGrades[gradeIndex] = Convert.ToInt32(Console.ReadLine());
        }

        Array.Sort(examGrades);

        int lowestGrade = examGrades[0];
        int highestGrade = examGrades[examGrades.Length - 1];

        int gradeTotal = 0;
        for (int gradeIndex = 0; gradeIndex < examGrades.Length; gradeIndex++)
        {
            gradeTotal += examGrades[gradeIndex];
        }
        double averageGrade = gradeTotal / 5.0;

        Console.WriteLine("\nLowest grade: {lowestGrade}");
        Console.WriteLine("Highest grade: {highestGrade}");
        Console.WriteLine("Average grade: {averageGrade}");
    }
}//////////////////////////////////////////////////////
///solve task 6


class Program25
{
    static void Main25()
    {
        Console.WriteLine("-- Filtered Shopping List --");

        List<string> shoppingList = new List<string>();

        Console.WriteLine("Enter shopping items one by one, type 'done' when you're finished.");
        string currentEntry = Console.ReadLine()!;

        while (currentEntry.ToLower() != "done")
        {
            shoppingList.Add(currentEntry);
            currentEntry = Console.ReadLine()!;
        }

        Console.WriteLine("\nYour shopping list before removal:");
        foreach (string listedItem in shoppingList)
        {
            Console.WriteLine($"- {listedItem}");
        }

        Console.Write("\nWhich item would you like to remove? ");
        string itemToRemove = Console.ReadLine()!;
        shoppingList.Remove(itemToRemove);

        Console.WriteLine("\nYour shopping list after removal:");
        foreach (string listedItem in shoppingList)
        {
            Console.WriteLine($"- {listedItem}");
        }
    }
}
//////////////////////////////////////////////////////////////////////////////
/////solve task 7

class Program26
{
    static void Main26()
    {
        Console.WriteLine("-- High Score Podium --");

        List<int> gameScores = new List<int>();

        for (int scoreCounter = 1; scoreCounter <= 5; scoreCounter++)
        {
            Console.Write("Enter score #{scoreCounter}: ");
            int scoreEntry = Convert.ToInt32(Console.ReadLine());
            gameScores.Add(scoreEntry);
        }

        gameScores.Sort();
        gameScores.Reverse();

        Console.WriteLine("\n----- Podium -----");
        Console.WriteLine("1st place: {gameScores[0]}");
        Console.WriteLine("2nd place: {gameScores[1]}");
        Console.WriteLine("3rd place: {gameScores[2]}");
    }
}////////////////////////////////////////////////////
//solve task 8
class Program27
{
    static void Main27()
    {
        Console.WriteLine("-- Undo Last Action --");

        Stack<string> actionHistory = new Stack<string>();

        Console.WriteLine("Type the actions you performed, one at a time. Type 'stop' when you're done.");
        string currentAction = Console.ReadLine()!;

        while (currentAction.ToLower() != "stop")
        {
            actionHistory.Push(currentAction);
            currentAction = Console.ReadLine()!;
        }

        Console.WriteLine("\nUndoing the last two actions...");

        string firstUndo = actionHistory.Pop();
        Console.WriteLine($"Undone: {firstUndo}");

        string secondUndo = actionHistory.Pop();
        Console.WriteLine($"Undone: {secondUndo}");

        Console.WriteLine("\nActions still remaining on the stack:");
        foreach (string remainingAction in actionHistory)
        {
            Console.WriteLine($"- {remainingAction}");
        }
    }
}
/////////////////////////////////////////////////////////
///solve task 9

class Program28
{
    static double CalculateAverage(List<int> gradesList)
    {
        int runningTotal = 0;
        foreach (int gradeValue in gradesList)
        {
            runningTotal += gradeValue;
        }
        return runningTotal / (double)gradesList.Count;
    }

    static int FindFirstFailing(List<int> gradesList)
    {
        return gradesList.Find(gradeValue => gradeValue < 60);
    }

    static void Main28()
    {
        Console.WriteLine("-- Grade Analyzer --");

        Console.Write("How many grades would you like to enter? ");
        int gradeCount = Convert.ToInt32(Console.ReadLine());

        List<int> enteredGrades = new List<int>();

        for (int gradeIndex = 1; gradeIndex <= gradeCount; gradeIndex++)
        {
            Console.Write("Enter grade #{gradeIndex}: ");
            int gradeValue = Convert.ToInt32(Console.ReadLine());
            enteredGrades.Add(gradeValue);
        }

        double classAverage = CalculateAverage(enteredGrades);
        int firstFailingGrade = FindFirstFailing(enteredGrades);

        Console.WriteLine("\nClass average: {classAverage}");

        if (firstFailingGrade == 0)
        {
            Console.WriteLine("No failing grades found (nothing below 60).");
        }
        else
        {
            Console.WriteLine("First failing grade found: {firstFailingGrade}");
        }
    }
}////////////////////////////////////////////////////
///solve task 10

class Program29
{
    static Queue<string> RemoveJob(Queue<string> originalQueue, string jobNameToCancel)
    {
        Queue<string> updatedQueue = new Queue<string>();

        while (originalQueue.Count > 0)
        {
            string currentJob = originalQueue.Dequeue();
            if (currentJob != jobNameToCancel)
            {
                updatedQueue.Enqueue(currentJob);
            }
        }

        return updatedQueue;
    }

    static void Main29()
    {
        Console.WriteLine("-- Print Queue Manager --");

        Queue<string> printJobs = new Queue<string>();

        Console.WriteLine("Enter print job names one by one, type 'done' when you're finished.");
        string jobEntry = Console.ReadLine()!;

        while (jobEntry.ToLower() != "done")
        {
            printJobs.Enqueue(jobEntry);
            jobEntry = Console.ReadLine()!;
        }

        Console.WriteLine("\nPrint queue before cancellation:");
        foreach (string queuedJob in printJobs)
        {
            Console.WriteLine("- {queuedJob}");
        }

        Console.Write("\nWhich job would you like to cancel? ");
        string jobToCancel = Console.ReadLine()!;

        printJobs = RemoveJob(printJobs, jobToCancel);

        Console.WriteLine("\nPrint queue after cancellation:");
        foreach (string queuedJob in printJobs)
        {
            Console.WriteLine("- {queuedJob}");
        }
    }
}