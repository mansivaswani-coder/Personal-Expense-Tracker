/*
===================================================================
PROJECT TITLE       : Personal Expense Tracker
LANGUAGE            : C# (.NET Core / .NET Framework)
DEVELOPED FOR       : College Project Submission
SYSTEM REQUIREMENTS : .NET SDK / Visual Studio, Windows/Linux/macOS
===================================================================
DESCRIPTION:
This is a console-based application designed to manage daily 
expenses. It supports full CRUD operations (Add, View, Delete) 
and uses File I/O (expenses.txt) for permanent data persistence.
===================================================================
*/
using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;

namespace ExpenseTracker
{
    class Expense
    {
        public double Amount { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public DateTime Date { get; set; }

        public Expense(double amount, string category, string description, DateTime date)
        {
            Amount = amount;
            Category = category;
            Description = description;
            Date = date;
        }

        public string ToFileString()
        {
            return $"{Amount}|{Category}|{Description}|{Date.ToString("yyyy-MM-dd")}";
        }

        public static Expense FromFileString(string line)
        {
            string[] parts = line.Split('|');
            if (parts.Length == 4)
            {
                double amount = double.Parse(parts[0]);
                string category = parts[1];
                string description = parts[2];
                DateTime date = DateTime.ParseExact(parts[3], "yyyy-MM-dd", CultureInfo.InvariantCulture);
                return new Expense(amount, category, description, date);
            }
            return null;
        }
    }

    class Program
    {
        private static List<Expense> expenses = new List<Expense>();
        private const string FileName = "expenses.txt";

        static void Main(string[] args)
        {
            LoadExpensesFromFile();
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("=======================================");
                Console.WriteLine("       PERSONAL EXPENSE TRACKER        ");
                Console.WriteLine("=======================================");
                Console.ResetColor();
                Console.WriteLine("1. Add Expense");
                Console.WriteLine("2. View All Expenses");
                Console.WriteLine("3. View Total Summary");
                Console.WriteLine("4. Delete an Expense"); // Naya Option!
                Console.WriteLine("5. Exit");
                Console.Write("\nChoose an option (1-5): ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        AddExpense();
                        break;
                    case "2":
                        ViewExpenses();
                        break;
                    case "3":
                        ViewSummary();
                        break;
                    case "4":
                        DeleteExpense(); // Naya Method call kiya
                        break;
                    case "5":
                        running = false;
                        Console.WriteLine("\nThank you for using Expense Tracker! Goodbye.");
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid option! Press any key to try again.");
                        Console.ResetColor();
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void AddExpense()
        {
            Console.Clear();
            Console.WriteLine("--- Add New Expense ---");

            double amount;
            while (true)
            {
                Console.Write("Enter Amount: ");
                if (double.TryParse(Console.ReadLine(), out amount) && amount > 0)
                    break;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Please enter a valid positive number.");
                Console.ResetColor();
            }

            Console.Write("Enter Category (e.g., Food, Travel): ");
            string category = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(category)) category = "General";

            Console.Write("Enter Description: ");
            string description = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(description)) description = "No description";

            Expense newExpense = new Expense(amount, category, description, DateTime.Now);
            expenses.Add(newExpense);
            SaveAllExpensesToFile(); // Poori list save karne ke liye updated method

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nExpense added successfully!");
            Console.ResetColor();
            Console.WriteLine("Press any key to return to Main Menu...");
            Console.ReadKey();
        }

        static void ViewExpenses()
        {
            Console.Clear();
            Console.WriteLine("--- All Expenses ---\n");

            if (expenses.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("No expenses recorded yet.");
                Console.ResetColor();
            }
            else
            {
                // S.No. (Serial Number) add kiya taaki delete karne me aasan ho
                Console.WriteLine(string.Format("{0,-5} | {1,-12} | {2,-15} | {3,-12} | {4,-20}", "S.No", "Date", "Category", "Amount", "Description"));
                Console.WriteLine(new string('-', 75));

                for (int i = 0; i < expenses.Count; i++)
                {
                    Console.WriteLine(string.Format("{0,-5} | {1,-12} | {2,-15} | {3,-12:F2} | {4,-20}",
                        (i + 1), expenses[i].Date.ToString("yyyy-MM-dd"), expenses[i].Category, expenses[i].Amount, expenses[i].Description));
                }
            }

            Console.WriteLine("\nPress any key to return to Main Menu...");
            Console.ReadKey();
        }

        static void ViewSummary()
        {
            Console.Clear();
            Console.WriteLine("--- Expense Summary ---\n");

            double total = 0;
            foreach (var exp in expenses)
            {
                total += exp.Amount;
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Total Transactions: {expenses.Count}");
            Console.WriteLine($"Total Money Spent : {total:F2}");
            Console.ResetColor();

            Console.WriteLine("\nPress any key to return to Main Menu...");
            Console.ReadKey();
        }

        // --- NAYA METHOD: Expense Delete Karne Ke Liye ---
        static void DeleteExpense()
        {
            Console.Clear();
            Console.WriteLine("--- Delete an Expense ---\n");

            if (expenses.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("No expenses to delete.");
                Console.ResetColor();
                Console.WriteLine("\nPress any key to return to Main Menu...");
                Console.ReadKey();
                return;
            }

            // Pehle expenses ki list dikhao taaki user S.No dekh sake
            Console.WriteLine(string.Format("{0,-5} | {1,-12} | {2,-15} | {3,-12} | {4,-20}", "S.No", "Date", "Category", "Amount", "Description"));
            Console.WriteLine(new string('-', 75));
            for (int i = 0; i < expenses.Count; i++)
            {
                Console.WriteLine(string.Format("{0,-5} | {1,-12} | {2,-15} | {3,-12:F2} | {4,-20}",
                    (i + 1), expenses[i].Date.ToString("yyyy-MM-dd"), expenses[i].Category, expenses[i].Amount, expenses[i].Description));
            }

            Console.Write("\nEnter the S.No of the expense you want to delete: ");
            int index;
            if (int.TryParse(Console.ReadLine(), out index) && index > 0 && index <= expenses.Count)
            {
                // List se hatao (C# me index 0 se start hota hai isliye -1 kiya)
                expenses.RemoveAt(index - 1);

                // Text file ko update karo
                SaveAllExpensesToFile();

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nExpense deleted successfully!");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nInvalid Serial Number!");
                Console.ResetColor();
            }

            Console.WriteLine("Press any key to return to Main Menu...");
            Console.ReadKey();
        }

        // Sabhi expenses ko file me rewrite karne ke liye simple method
        static void SaveAllExpensesToFile()
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(FileName, false)) // false ka matlab purana data overwrite hoga
                {
                    foreach (var exp in expenses)
                    {
                        sw.WriteLine(exp.ToFileString());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error saving data: " + ex.Message);
            }
        }

        static void LoadExpensesFromFile()
        {
            if (!File.Exists(FileName)) return;

            try
            {
                string[] lines = File.ReadAllLines(FileName);
                foreach (string line in lines)
                {
                    Expense exp = Expense.FromFileString(line);
                    if (exp != null)
                    {
                        expenses.Add(exp);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading data: " + ex.Message);
            }
        }
    }
}
