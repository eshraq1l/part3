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

