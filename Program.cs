namespace TestApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("=== Simple Calculator ===");
                Console.WriteLine("1. Addition");
                Console.WriteLine("2. Subtraction");
                Console.WriteLine("3. Multiplication");
                Console.WriteLine("4. Division");
                Console.WriteLine("5. Square Root");
                Console.WriteLine("6. Exit");
                Console.Write("Choose an option (1-6): ");

                string choice = Console.ReadLine();

                if (choice == "6")
                {
                    running = false;
                    Console.WriteLine("Exiting the calculator. Goodbye!");
                }
                else
                {
                    Console.Write("Enter first number: ");
                    double num1 = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Enter second number: ");
                    double num2 = Convert.ToDouble(Console.ReadLine());

                    double result = 0;

                    switch (choice)
                    {
                        case "1":
                            result = num1 + num2;
                            Console.WriteLine($"Result: {num1} + {num2} = {result}");
                            break;

                        case "2":
                            result = num1 - num2;
                            Console.WriteLine($"Result: {num1} - {num2} = {result}");
                            break;

                        case "3":
                            result = num1 * num2;
                            Console.WriteLine($"Result: {num1} * {num2} = {result}");
                            break;

                        case "4":
                            if (num2 != 0)
                            {
                                result = num1 / num2;
                                Console.WriteLine($"Result: {num1} / {num2} = {result}");
                            }
                            else
                            {
                                Console.WriteLine("Error: Division by zero is not allowed.");
                            }
                            break;
                        case "5":
                            Console.Write("Enter a number: ");
                            double num = Convert.ToDouble(Console.ReadLine());
                            if (num >= 0)
                            {
                                double sqrt = Math.Sqrt(num);
                                Console.WriteLine($"Square root of {num} = {sqrt}");
                            }
                            else
                            {
                                Console.WriteLine("Error: Cannot calculate square root of a negative number.");
                            }
                            break;

                        default:
                            Console.WriteLine("Invalid choice! Please select between 1-5.");
                            break;
                    }
                }

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
        }
        }
}
