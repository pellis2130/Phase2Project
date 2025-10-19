// ---------------------------------------------------
// Calculator Project - Phase 2
// Developed by Princess Ellis
// Date: 10/19/2025
// ---------------------------------------------------
// Description:
// This phase expands upon the Week 1 calculator by
// incorporating classes, looping, and decision control.
// The program displays a menu, allows users to choose
// arithmetic operations, performs calculations, and
// repeats until the user chooses to quit.
// ---------------------------------------------------

using System;

namespace CalculatorApp
{
    // Handles mathematical operations
    public class Calculator
    {
        public double Add(double a, double b) => a + b;
        public double Subtract(double a, double b) => a - b;
        public double Multiply(double a, double b) => a * b;

        public double Divide(double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine("Error: Cannot divide by zero.");
                return double.NaN;
            }
            return a / b;
        }
    }

    // Handles user interaction and input validation
    public class UserInterface
    {
        public void DisplayHeader()
        {
            Console.WriteLine("====================================");
            Console.WriteLine(" Princess Ellis' Calculator - Phase 2 ");
            Console.WriteLine("====================================");
        }

        public void DisplayMenu()
        {
            Console.WriteLine("\nSelect an operation:");
            Console.WriteLine("1. Add");
            Console.WriteLine("2. Subtract");
            Console.WriteLine("3. Multiply");
            Console.WriteLine("4. Divide");
            Console.WriteLine("5. Quit");
        }

        public int GetMenuChoice()
        {
            while (true)
            {
                Console.Write("Enter your choice (1–5): ");
                string? input = Console.ReadLine();
                if (int.TryParse(input, out int choice) && choice >= 1 && choice <= 5)
                    return choice;
                Console.WriteLine("Invalid choice. Please enter a number between 1 and 5.");
            }
        }

        public double GetNumber(string message)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();
                if (double.TryParse(input, out double number))
                    return number;
                Console.WriteLine("Error: Please enter a valid number.");
            }
        }

        public void ShowResult(string operation, double a, double b, double result)
        {
            Console.WriteLine($"Result of {operation}: {a} and {b} = {result}");
        }

        public void DisplayExitMessage()
        {
            Console.WriteLine("\nThank you for using Princess Ellis' Calculator!");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            UserInterface ui = new UserInterface();
            Calculator calc = new Calculator();

            ui.DisplayHeader();
            bool running = true;

            while (running)
            {
                ui.DisplayMenu();
                int choice = ui.GetMenuChoice();

                if (choice == 5)
                {
                    running = false;
                    ui.DisplayExitMessage();
                    break;
                }

                double num1 = ui.GetNumber("Enter first number: ");
                double num2 = ui.GetNumber("Enter second number: ");
                double result = 0;
                string operation = "";

                switch (choice)
                {
                    case 1:
                        operation = "Addition";
                        result = calc.Add(num1, num2);
                        break;
                    case 2:
                        operation = "Subtraction";
                        result = calc.Subtract(num1, num2);
                        break;
                    case 3:
                        operation = "Multiplication";
                        result = calc.Multiply(num1, num2);
                        break;
                    case 4:
                        operation = "Division";
                        result = calc.Divide(num1, num2);
                        break;
                }

                if (!double.IsNaN(result))
                    ui.ShowResult(operation, num1, num2, result);

                Console.WriteLine(); // spacing
            }
        }
    }
}
