using System;

namespace CalculatorApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Simple Calculator ===");
            Console.WriteLine("Operations: +  -  *  /  %  ^ (power)");
            Console.WriteLine("Type 'exit' to quit.\n");

            while (true)
            {
                try
                {
                    Console.Write("Enter first number (or 'exit'): ");
                    string input1 = Console.ReadLine();

                    if (input1?.ToLower() == "exit")
                        break;

                    if (!double.TryParse(input1, out double num1))
                    {
                        Console.WriteLine("❌ Invalid number. Try again.\n");
                        continue;
                    }

                    Console.Write("Enter operator (+, -, *, /, %, ^): ");
                    string op = Console.ReadLine();

                    Console.Write("Enter second number: ");
                    if (!double.TryParse(Console.ReadLine(), out double num2))
                    {
                        Console.WriteLine("❌ Invalid number. Try again.\n");
                        continue;
                    }

                    double result = Calculate(num1, num2, op);
                    Console.WriteLine($"✅ Result: {result}\n");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"⚠️ Error: {ex.Message}\n");
                }
            }

            Console.WriteLine("Goodbye 👋");
        }

        static double Calculate(double a, double b, string op)
        {
            switch (op)
            {
                case "+": return a + b;
                case "-": return a - b;
                case "*": return a * b;
                case "/":
                    if (b == 0) throw new DivideByZeroException("Division by zero not allowed.");
                    return a / b;
                case "%":
                    if (b == 0) throw new DivideByZeroException("Modulo by zero not allowed.");
                    return a % b;
                case "^": return Math.Pow(a, b);
                default: throw new ArgumentException("Unknown operator.");
            }
        }
    }
}
