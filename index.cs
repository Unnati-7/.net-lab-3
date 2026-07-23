using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_3
{
    class Expense
    {
        public string Category { get; set; }
        public double Amount { get; set; }
        public Expense(string category, double amount)  // Constructor
        {
            Category = category;
            Amount = amount;
        }
        public void Display()    // Display Expense
        {
            Console.WriteLine($"Category : {Category}");
            Console.WriteLine($"Amount   : ${Amount}");
            Console.WriteLine("----------------------------");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            List<Expense> expenses = new List<Expense>();

            try
            {
                Console.Write("Enter number of expenses: ");
                int n = Convert.ToInt32(Console.ReadLine());

                if (n <= 0)
                    throw new Exception("Number of expenses must be greater than zero.");

                for (int i = 1; i <= n; i++)
                {
                    Console.WriteLine($"\nExpense {i}");
                    Console.Write("Enter Category: ");
                    string category = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(category))
                        throw new Exception("Category cannot be empty.");

                    Console.Write("Enter Amount:$ ");
                    double amount = Convert.ToDouble(Console.ReadLine());

                    if (amount <= 0)
                        throw new Exception("Amount must be greater than zero.");

                    Expense exp = new Expense(category, amount);
                    expenses.Add(exp);
                }

                Console.WriteLine("\n===== Expense Details =====");
                double total = 0;
                foreach (Expense exp in expenses)
                {
                    exp.Display();
                    total += exp.Amount;
                }
                Console.WriteLine($"Total Expense : ${total}");
            }
            catch (FormatException)
            {
                Console.WriteLine("\nError: Please enter a valid numeric value.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("\nError: Number entered is too large.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("\nError: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("\nProgram Executed Successfully.");
            }
            Console.ReadKey();
        }
    }

}
