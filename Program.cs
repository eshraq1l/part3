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
//////////////////////////////////////////////////////////////////////////////////////////
///part 4 solution 
///Task 1 - Personalized Welcome Function

class Program13
{
    static void PrintWelcome(string userName)
    {
        Console.WriteLine($"Welcome aboard, {userName}! We're really glad you're here.");
    }

    static void Main()
    {
        Console.WriteLine("=== Personalized Welcome ===");

        Console.Write("What's your name? ");
        string enteredName = Console.ReadLine()!;

        PrintWelcome(enteredName);
    }
}
///////////////////////////////////////////////////////////
///solve Task 2 - Square Number Function


class Program14
{
    static int Square(int number)
    {
        return number * number;
    }

    static void Main()
    {
        Console.WriteLine(" Square Number ");

        Console.Write("Enter number: ");
        int userNumber = Convert.ToInt32(Console.ReadLine());

        int squaredResult = Square(userNumber);

        Console.WriteLine("{userNumber} squared is {squaredResult}");
    }
}//////////////////////////////////////////////////////////
//solve Task 3 - Celsius to Fahrenheit Function

class Program15
{
    static double CelsiusToFahrenheit(double celsiusValue)
    {
        double fahrenheitValue = (celsiusValue * 9 / 5) + 32;
        return fahrenheitValue;
    }

    static void Main15()
    {
        Console.WriteLine("=== Celsius to Fahrenheit Converter ===");

        Console.Write("Enter a temperature in Celsius: ");
        double celsiusInput = Convert.ToDouble(Console.ReadLine());

        double convertedTemp = CelsiusToFahrenheit(celsiusInput);

        Console.WriteLine($"{celsiusInput}°C is equal to {convertedTemp}°F");
    }
}
///////////////////////////////////////////////////////////////////////
///solve Task 4 - Fixed Menu Display Function


class Program16
{
    static void DisplayMenu()
    {
        Console.WriteLine("-----((((( Main Menu )))))-----");
        Console.WriteLine("1) Start");
        Console.WriteLine("2) Help");
        Console.WriteLine("3) Exit");
        Console.WriteLine("----------------------");
    }

    static void Main16()
    {
        Console.WriteLine("(( Fixed Menu Display ))");
        DisplayMenu();
    }
}/////////////////////////////////////
//////////solve Task 5 - Even or Odd Function


class Program17
{
    static bool IsEven(int number)
    {
        return number % 2 == 0;
    }

    static void Main17()
    {
        Console.WriteLine(" Even or Odd Checker ");

        Console.Write("Enter number: ");
        int userNumber = Convert.ToInt32(Console.ReadLine());

        bool numberIsEven = IsEven(userNumber);

        if (numberIsEven)
        {
            Console.WriteLine("{userNumber} is Even");
        }
        else
        {
            Console.WriteLine("{userNumber} is Odd");
        }
    }
}
////////////////////////////////////////////////////////
///solve Task 6 - Rectangle Area & Perimeter Functions
///using System;

class Program18
{
    static double CalculateArea(double length, double width)
    {
        return length * width;
    }

    static double CalculatePerimeter(double length, double width)
    {
        return 2 * (length + width);
    }

    static void Main18()
    {
        Console.WriteLine(" Rectangle Area & Perimeter ");

        Console.Write("Enter the rectangle's length: ");
        double rectLength = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter the rectangle's width: ");
        double rectWidth = Convert.ToDouble(Console.ReadLine());

        double areaResult = CalculateArea(rectLength, rectWidth);
        double perimeterResult = CalculatePerimeter(rectLength, rectWidth);

        Console.WriteLine("Area: {areaResult}");
        Console.WriteLine("Perimeter: {perimeterResult}");
    }
}
//////////////////////////////////////////////////////////////////////////
///////////solve Task 7 - Grade Letter Function
///


class Program19
{
    static string GetGradeLetter(int score)
    {
        if (score >= 90)
        {
            return "A";
        }
        else if (score >= 80)
        {
            return "B";
        }
        else if (score >= 70)
        {
            return "C";
        }
        else if (score >= 60)
        {
            return "D";
        }
        else
        {
            return "F";
        }
    }

    static void Main19()
    {
        Console.WriteLine(" Grade Letter Lookup ");

        Console.Write("Enter the exam score: ");
        int examScore = Convert.ToInt32(Console.ReadLine());

        string letterGrade = GetGradeLetter(examScore);

        Console.WriteLine("A score of {examScore} corresponds to grade: {letterGrade}");
    }
}////////////////////////////////////////////////////////////////////////
 //solve Task 8 - Countdown Function
 

class Program20
{
    static void Countdown(int startingNumber)
    {
        for (int currentNumber = startingNumber; currentNumber >= 1; currentNumber--)
        {
            Console.WriteLine(currentNumber);
        }
        Console.WriteLine("Liftoff!");
    }

    static void Main20()
    {
        Console.WriteLine(" Countdown ");

        Console.Write("Enter a starting number: ");
        int startValue = Convert.ToInt32(Console.ReadLine()!);

        Countdown(startValue);
    }
}