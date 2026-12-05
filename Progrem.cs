using System;

class Program
{
    static void Calculator()
    {
        Console.WriteLine("\n--- Simple Calculator ---");

        Console.Write("Enter first number: ");
        double num1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter second number: ");
        double num2 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Choose operation (+, -, *, /): ");
        string operation = Console.ReadLine();

        double result = 0;

        switch (operation)
        {
            case "+":
                result = num1 + num2;
                break;

            case "-":
                result = num1 - num2;
                break;

            case "*":
                result = num1 * num2;
                break;

            case "/":
                if (num2 == 0)
                {
                    Console.WriteLine("Error: Cannot divide by zero.");
                    return;
                }
                result = num1 / num2;
                break;

            default:
                Console.WriteLine("Invalid operation.");
                return;
        }

        Console.WriteLine("Result: " + result);
    }

    static void TemperatureConverter()
    {
        Console.WriteLine("\n--- Temperature Converter ---");

        Console.Write("Enter C for Celsius to Fahrenheit or F for Fahrenheit to Celsius: ");
        string choice = Console.ReadLine().ToUpper();

        Console.Write("Enter temperature: ");
        double temperature = Convert.ToDouble(Console.ReadLine());

        if (choice == "C")
        {
            double result = temperature * 1.8 + 32;
            Console.WriteLine($"{temperature}°C = {result:F2}°F");
        }
        else if (choice == "F")
        {
            double result = (temperature - 32) / 1.8;
            Console.WriteLine($"{temperature}°F = {result:F2}°C");
        }
        else
        {
            Console.WriteLine("Invalid choice.");
        }
    }

    static void StudentGradeAverage()
    {
        Console.WriteLine("\n--- Student Grade Average ---");

        Console.Write("Enter number of grades: ");
        int numberOfGrades = Convert.ToInt32(Console.ReadLine());

        if (numberOfGrades <= 0)
        {
            Console.WriteLine("Number of grades must be positive.");
            return;
        }

        double total = 0;

        for (int i = 1; i <= numberOfGrades; i++)
        {
            Console.Write("Enter grade " + i + " (1-6): ");
            double grade = Convert.ToDouble(Console.ReadLine());

            if (grade < 1 || grade > 6)
            {
                Console.WriteLine("Invalid grade. Enter a grade between 1 and 6.");
                return;
            }

            total += grade;
        }

        double average = total / numberOfGrades;

        Console.WriteLine("Average: " + average.ToString("F2"));

        if (average >= 3.0)
        {
            Console.WriteLine("The student passed.");
        }
        else
        {
            Console.WriteLine("The student failed.");
        }
    }

    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("\n========== MAIN MENU ==========");
            Console.WriteLine("1. Simple Calculator");
            Console.WriteLine("2. Temperature Converter");
            Console.WriteLine("3. Student Grade Average");
            Console.WriteLine("0. Exit");

            Console.Write("Choose a task: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Calculator();
                    break;

                case "2":
                    TemperatureConverter();
                    break;

                case "3":
                    StudentGradeAverage();
                    break;

                case "0":
                    Console.WriteLine("Goodbye!");
                    return;

                default:
                    Console.WriteLine("Invalid choice. Try again.");
                    break;
            }
        }
    }
}
