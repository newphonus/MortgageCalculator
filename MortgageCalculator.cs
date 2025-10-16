using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MortgageCalculator
{
    class LoanRecord
    {
        public string Name { get; set; }
        public double Principal { get; set; }
        public double InterestRate { get; set; }
        public int Years { get; set; }
        public double MonthlyPayment { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    class MortgageCalculator
    {
        private List<LoanRecord> records;
        private string filename;

        public MortgageCalculator(string filename)
        {
            this.filename = filename;
            records = new List<LoanRecord>();
            LoadRecords();
        }

        private void LoadRecords()
        {
            if (File.Exists(filename))
            {
                var lines = File.ReadAllLines(filename);
                foreach (var line in lines)
                {
                    var parts = line.Split('|');
                    if (parts.Length == 6)
                    {
                        records.Add(new LoanRecord
                        {
                            Name = parts[0],
                            Principal = double.Parse(parts[1]),
                            InterestRate = double.Parse(parts[2]),
                            Years = int.Parse(parts[3]),
                            MonthlyPayment = double.Parse(parts[4]),
                            CreatedAt = DateTime.Parse(parts[5])
                        });
                    }
                }
            }
        }

        private void SaveRecords()
        {
            var lines = records.Select(r =>
                $"{r.Name}|{r.Principal}|{r.InterestRate}|{r.Years}|{r.MonthlyPayment}|{r.CreatedAt}");
            File.WriteAllLines(filename, lines);
        }

        public double CalculateMonthlyPayment(double principal, double annualRate, int years)
        {
            double monthlyRate = annualRate / 100 / 12;
            int months = years * 12;

            if (monthlyRate == 0)
            {
                return principal / months;
            }

            double payment = principal * (monthlyRate * Math.Pow(1 + monthlyRate, months)) /
                           (Math.Pow(1 + monthlyRate, months) - 1);

            return payment;
        }

        public void ShowAmortizationSchedule(double principal, double annualRate, int years)
        {
            double monthlyPayment = CalculateMonthlyPayment(principal, annualRate, years);
            double monthlyRate = annualRate / 100 / 12;
            int months = years * 12;
            double balance = principal;

            Console.WriteLine("\n=== Amortization Schedule ===");
            Console.WriteLine("Month | Payment | Principal | Interest | Balance");
            Console.WriteLine(new string('-', 60));

            for (int month = 1; month <= Math.Min(months, 12); month++)
            {
                double interestPayment = balance * monthlyRate;
                double principalPayment = monthlyPayment - interestPayment;
                balance -= principalPayment;

                Console.WriteLine($"{month,5} | {monthlyPayment,7:F2} | {principalPayment,9:F2} | " +
                                $"{interestPayment,8:F2} | {balance,7:F2}");
            }

            if (months > 12)
            {
                Console.WriteLine("... (showing first 12 months only)");
            }
        }

        public void CalculateTotalCost(double principal, double annualRate, int years)
        {
            double monthlyPayment = CalculateMonthlyPayment(principal, annualRate, years);
            int months = years * 12;
            double totalPaid = monthlyPayment * months;
            double totalInterest = totalPaid - principal;

            Console.WriteLine("\n=== Loan Summary ===");
            Console.WriteLine($"Loan Amount: ${principal:N2}");
            Console.WriteLine($"Interest Rate: {annualRate}%");
            Console.WriteLine($"Loan Term: {years} years ({months} months)");
            Console.WriteLine($"Monthly Payment: ${monthlyPayment:N2}");
            Console.WriteLine($"Total Amount Paid: ${totalPaid:N2}");
            Console.WriteLine($"Total Interest Paid: ${totalInterest:N2}");
        }

        public void CompareLoans(List<(double rate, int years)> options, double principal)
        {
            Console.WriteLine("\n=== Loan Comparison ===");
            Console.WriteLine("Option | Rate | Years | Monthly | Total Interest");
            Console.WriteLine(new string('-', 60));

            int optionNum = 1;
            foreach (var option in options)
            {
                double monthly = CalculateMonthlyPayment(principal, option.rate, option.years);
                double totalPaid = monthly * option.years * 12;
                double interest = totalPaid - principal;

                Console.WriteLine($"{optionNum,6} | {option.rate,4}% | {option.years,5} | " +
                                $"${monthly,7:F2} | ${interest,14:N2}");
                optionNum++;
            }
        }

        public void SaveLoanRecord(string name, double principal, double rate, int years)
        {
            double monthly = CalculateMonthlyPayment(principal, rate, years);
            var record = new LoanRecord
            {
                Name = name,
                Principal = principal,
                InterestRate = rate,
                Years = years,
                MonthlyPayment = monthly,
                CreatedAt = DateTime.Now
            };

            records.Add(record);
            SaveRecords();
            Console.WriteLine("Loan record saved");
        }

        public void ViewRecords()
        {
            if (records.Count == 0)
            {
                Console.WriteLine("No saved records");
                return;
            }

            Console.WriteLine("\n=== Saved Loan Records ===");
            foreach (var record in records)
            {
                Console.WriteLine($"\nName: {record.Name}");
                Console.WriteLine($"Principal: ${record.Principal:N2}");
                Console.WriteLine($"Rate: {record.InterestRate}%");
                Console.WriteLine($"Term: {record.Years} years");
                Console.WriteLine($"Monthly Payment: ${record.MonthlyPayment:N2}");
                Console.WriteLine($"Created: {record.CreatedAt}");
            }
        }

        public double CalculateAffordableLoan(double monthlyPayment, double annualRate, int years)
        {
            double monthlyRate = annualRate / 100 / 12;
            int months = years * 12;

            if (monthlyRate == 0)
            {
                return monthlyPayment * months;
            }

            double principal = monthlyPayment * (Math.Pow(1 + monthlyRate, months) - 1) /
                             (monthlyRate * Math.Pow(1 + monthlyRate, months));

            return principal;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var calculator = new MortgageCalculator("loans.txt");

            while (true)
            {
                Console.WriteLine("\n=== Mortgage Calculator ===");
                Console.WriteLine("1. Calculate Monthly Payment");
                Console.WriteLine("2. View Amortization Schedule");
                Console.WriteLine("3. Calculate Total Cost");
                Console.WriteLine("4. Compare Loan Options");
                Console.WriteLine("5. Calculate Affordable Loan");
                Console.WriteLine("6. Save Loan Record");
                Console.WriteLine("7. View Saved Records");
                Console.WriteLine("8. Exit");

                Console.Write("\nEnter choice: ");
                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            Console.Write("Loan amount: ");
                            double principal = double.Parse(Console.ReadLine());
                            Console.Write("Annual interest rate (%): ");
                            double rate = double.Parse(Console.ReadLine());
                            Console.Write("Loan term (years): ");
                            int years = int.Parse(Console.ReadLine());

                            double monthly = calculator.CalculateMonthlyPayment(principal, rate, years);
                            Console.WriteLine($"\nMonthly Payment: ${monthly:N2}");
                            break;

                        case "2":
                            Console.Write("Loan amount: ");
                            principal = double.Parse(Console.ReadLine());
                            Console.Write("Annual interest rate (%): ");
                            rate = double.Parse(Console.ReadLine());
                            Console.Write("Loan term (years): ");
                            years = int.Parse(Console.ReadLine());

                            calculator.ShowAmortizationSchedule(principal, rate, years);
                            break;

                        case "3":
                            Console.Write("Loan amount: ");
                            principal = double.Parse(Console.ReadLine());
                            Console.Write("Annual interest rate (%): ");
                            rate = double.Parse(Console.ReadLine());
                            Console.Write("Loan term (years): ");
                            years = int.Parse(Console.ReadLine());

                            calculator.CalculateTotalCost(principal, rate, years);
                            break;

                        case "4":
                            Console.Write("Loan amount: ");
                            principal = double.Parse(Console.ReadLine());

                            var options = new List<(double, int)>
                            {
                                (3.5, 15),
                                (4.0, 20),
                                (4.5, 30)
                            };

                            calculator.CompareLoans(options, principal);
                            break;

                        case "5":
                            Console.Write("Maximum monthly payment: ");
                            double maxMonthly = double.Parse(Console.ReadLine());
                            Console.Write("Annual interest rate (%): ");
                            rate = double.Parse(Console.ReadLine());
                            Console.Write("Loan term (years): ");
                            years = int.Parse(Console.ReadLine());

                            double affordable = calculator.CalculateAffordableLoan(maxMonthly, rate, years);
                            Console.WriteLine($"\nYou can afford a loan of: ${affordable:N2}");
                            break;

                        case "6":
                            Console.Write("Loan name: ");
                            string name = Console.ReadLine();
                            Console.Write("Loan amount: ");
                            principal = double.Parse(Console.ReadLine());
                            Console.Write("Annual interest rate (%): ");
                            rate = double.Parse(Console.ReadLine());
                            Console.Write("Loan term (years): ");
                            years = int.Parse(Console.ReadLine());

                            calculator.SaveLoanRecord(name, principal, rate, years);
                            break;

                        case "7":
                            calculator.ViewRecords();
                            break;

                        case "8":
                            return;

                        default:
                            Console.WriteLine("Invalid choice");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }
    }
}
