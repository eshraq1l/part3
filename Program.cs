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