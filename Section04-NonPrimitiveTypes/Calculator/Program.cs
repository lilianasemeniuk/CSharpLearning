namespace Calculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the first number: ");
            string input1 = Console.ReadLine();

            Console.Write("Enter the second number: ");
            string input2 = Console.ReadLine();

            Console.Write("Enter the operation (+, -, *, /): ");
            string operation = Console.ReadLine();

            double num1 = Convert.ToDouble(input1);
            double num2 = Convert.ToDouble(input2);

            switch (operation)
            {
                case "+":
                    double sum = MathOperations.Add(num1, num2);
                    Console.WriteLine($"Result: {sum}");
                    break;
                case "-":
                    double difference = MathOperations.Subtract(num1, num2);
                    Console.WriteLine($"Result: {difference}");
                    break;
                case "*":
                    double product = MathOperations.Multiply(num1, num2);
                    Console.WriteLine($"Result: {product}");
                    break;
                case "/":
                    if (num2 == 0)
                    {
                        Console.WriteLine("Error: division by zero is not allowed");
                    }
                    else
                    {
                        Console.WriteLine($"Result: {num1 / num2}");
                    }
                    break;
                default:
                    Console.WriteLine("Invalid operator");
                    break;
            }
        }
    }
}
