using System;
using System.IO;

namespace ConsoleApp1
{
    class Program
    {
        static string logPath = "output.txt";

        static void Main(string[] args)
        {
            // Clear file before starting
            File.WriteAllText(logPath, "");

            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== C# Assignment Menu =====");
                Console.WriteLine("1. Display Hello Message");
                Console.WriteLine("2. Perform Arithmetic Operations");
                Console.WriteLine("3. Calculator Using Switch");
                Console.WriteLine("4. Display Name 10 Times");
                Console.WriteLine("5. Display Even Numbers (All Loops)");
                Console.WriteLine("6. Display Odd Numbers (All Loops)");
                Console.WriteLine("7. Display Multiplication Table (All Loops)");
                Console.WriteLine("8. Display Numbers from 100 to 5 (gap 3)");
                Console.WriteLine("9. Display Variables in One Line");
                Console.WriteLine("10. Display Variables on Separate Lines");
                Console.WriteLine("11. Exit");
                Console.Write("Enter your choice (1-11): ");

                int choice = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine();

                switch (choice)
                {
                    case 1: DisplayHello(); break;
                    case 2: ArithmeticOperations(); break;
                    case 3: Calculator(); break;
                    case 4: DisplayName(); break;
                    case 5: EvenNumbers(); break;
                    case 6: OddNumbers(); break;
                    case 7: MultiplicationTable(); break;
                    case 8: NumbersWithGap(); break;
                    case 9: VariablesOneLine(); break;
                    case 10: VariablesSeparateLines(); break;
                    case 11:
                        Console.WriteLine("Exiting program...");
                        return;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }

                Console.WriteLine("\nPress any key to return to the menu...");
                Console.ReadKey();
            }
        }

        static void Log(string text)
        {
            Console.WriteLine(text);
            File.AppendAllText(logPath, text + Environment.NewLine);
        }

        static void DisplayHello()
        {
            Log("-- Task 1: Hello Message --");
            Log("Hello! Welcome to the C# Assignment.");
        }

        static void ArithmeticOperations()
        {
            Log("-- Task 2: Arithmetic Operations --");
            int a = 10, b = 5;
            Log($"Addition: {a + b}");
            Log($"Subtraction: {a - b}");
            Log($"Product: {a * b}");
            if (b != 0)
                Log($"Quotient: {a / b}");
            else
                Log("Division by zero is not allowed.");
        }

        static void Calculator()
        {
            Log("-- Task 3: Calculator --");
            Console.Write("Enter first number: ");
            int x = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter second number: ");
            int y = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter operation (+, -, *, /): ");
            char op = Convert.ToChar(Console.ReadLine());

            string result = "Invalid operator";

            switch (op)
            {
                case '+': result = $"Result: {x + y}"; break;
                case '-': result = $"Result: {x - y}"; break;
                case '*': result = $"Result: {x * y}"; break;
                case '/':
                    result = (y != 0) ? $"Result: {x / y}" : "Cannot divide by zero.";
                    break;
            }

            Log(result);
        }

        static void DisplayName()
        {
            Log("-- Task 4: Display Name 10 Times --");
            for (int i = 1; i <= 10; i++)
            {
                Log($"{i}. Prajakta");
            }
        }

        static void EvenNumbers()
        {
            Log("-- Task 5: Even Numbers --");

            Log("For Loop:");
            for (int i = 2; i <= 20; i += 2)
                Log(i.ToString());

            Log("While Loop:");
            int j = 2;
            while (j <= 20)
            {
                Log(j.ToString());
                j += 2;
            }

            Log("Do While Loop:");
            int k = 2;
            do
            {
                Log(k.ToString());
                k += 2;
            } while (k <= 20);
        }

        static void OddNumbers()
        {
            Log("-- Task 6: Odd Numbers --");

            Log("For Loop:");
            for (int i = 1; i < 20; i += 2)
                Log(i.ToString());

            Log("While Loop:");
            int j = 1;
            while (j < 20)
            {
                Log(j.ToString());
                j += 2;
            }

            Log("Do While Loop:");
            int k = 1;
            do
            {
                Log(k.ToString());
                k += 2;
            } while (k < 20);
        }

        static void MultiplicationTable()
        {
            Log("-- Task 7: Multiplication Table --");
            Console.Write("Enter number for table: ");
            int num = Convert.ToInt32(Console.ReadLine());

            Log("For Loop:");
            for (int i = 1; i <= 10; i++)
                Log($"{num} x {i} = {num * i}");

            Log("While Loop:");
            int j = 1;
            while (j <= 10)
            {
                Log($"{num} x {j} = {num * j}");
                j++;
            }

            Log("Do While Loop:");
            int k = 1;
            do
            {
                Log($"{num} x {k} = {num * k}");
                k++;
            } while (k <= 10);
        }

        static void NumbersWithGap()
        {
            Log("-- Task 8: Numbers from 100 to 5 with gap of 3 --");
            for (int i = 100; i >= 5; i -= 3)
                Log(i.ToString());
        }

        static void VariablesOneLine()
        {
            Log("-- Task 9: Variables in One Line --");
            int p = 1, q = 2, r = 3;
            Log($"Values: p = {p}, q = {q}, r = {r}");
        }

        static void VariablesSeparateLines()
        {
            Log("-- Task 10: Variables on Separate Lines --");
            int s = 4, t = 5, u = 6;
            Log($"s = {s}");
            Log($"t = {t}");
            Log($"u = {u}");
        }
    }
}
