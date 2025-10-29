

class Program
{
    static void Main(string[] args)
    {
        var calculator = new CalculatorBase();
        do
        {
            Console.WriteLine("Welcome to Grads.Calculator");
            Console.Write("\nPlease enter the first number: ");
            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("\nEnter an option: ");
            Console.WriteLine("\t+ : Add");
            Console.WriteLine("\t- : Subtract");
            Console.WriteLine("\t* : Multiply");
            Console.WriteLine("\t/ : Divide");
            Console.Write("Enter an option: ");

            char operation1 = Console.ReadKey().KeyChar;

            Console.Write("\nPlease neter the second number: ");
            double num2 = Convert.ToDouble(Console.ReadLine());

            try
            {
                double result = calculator.Operation(num1, operation1, num2);
                Console.WriteLine($"\nResult: {result}");
            }
            catch (Exception)
            {
                Console.WriteLine($"\nError: Please try again");
            }
            Console.Write("Would you like to continue? (Yes, No): ");
        }

        while (Console.ReadLine().ToUpper() == "Y");

        Console.WriteLine("Cose program!");
    }
}
