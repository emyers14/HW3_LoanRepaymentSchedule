// Ethan Myers
// 02/13/2026

using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        CultureInfo culture = CultureInfo.GetCultureInfo("en-US");

        Console.WriteLine("===============================================");
        Console.WriteLine("Homework 3 - Loan Repayment Schedule");
        Console.WriteLine("===============================================\n");

        decimal loanAmount = ReadDecimalInRange(
            prompt: "Enter loan amount (min 5000, max 500000): ",
            min: 5000m,
            max: 500000m);

        decimal yearlyRatePercent = ReadDecimalInRange(
            prompt: "Enter yearly interest rate (percent, e.g., 5.6): ",
            min: 0m,
            max: 100m);

        int years = ReadIntInRange(
            prompt: "Enter years to pay back the loan (e.g., 30): ",
            min: 1,
            max: 100);

        int paymentsPerYear = ReadIntInRange(
            prompt: "Enter payments per year (use 12 for monthly): ",
            min: 1,
            max: 365);

        int totalPayments = years * paymentsPerYear;

        decimal yearlyRateDecimal = yearlyRatePercent / 100m; // e.g., 5.6 -> 0.056
        decimal paymentPerPeriod = CalculatePaymentPerPeriod(loanAmount, yearlyRateDecimal, paymentsPerYear, totalPayments);

        Console.WriteLine("\n-----------------------------------------------");
        Console.WriteLine("Input Items to Generate Loan Repayment Schedule:");
        Console.WriteLine("-----------------------------------------------");
        Console.WriteLine($"Loan Amount:            {loanAmount.ToString("C", culture)}");
        Console.WriteLine($"Yearly Interest Rate:   {yearlyRatePercent}%  (decimal {yearlyRateDecimal})");
        Console.WriteLine($"Years:                  {years}");
        Console.WriteLine($"Payments per year:      {paymentsPerYear}");
        Console.WriteLine($"Total Payments:         {totalPayments}");
        Console.WriteLine($"Payment per period:     {paymentPerPeriod.ToString("C", culture)}");

        Console.WriteLine("\n\t\tLoan Repayment Schedule\n");
        Console.WriteLine("Payment Num\tDate\t\tPayment\t\tInterest\tPrincipal\tBalance");

        decimal balance = loanAmount;
        decimal totalPaid = 0m;
        decimal totalInterest = 0m;

        // Row 0 like the example: payment 0, interest 0, principal 0, balance = original
        DateTime startDate = DateTime.Today;
        Console.WriteLine($"{0}\t\t{startDate.ToString("M/d/yyyy")}\t{0m.ToString("C", culture)}\t{0m.ToString("C", culture)}\t{0m.ToString("C", culture)}\t{balance.ToString("C", culture)}");

        for (int paymentNum = 1; paymentNum <= totalPayments; paymentNum++)
        {
            DateTime payDate = AddPaymentPeriod(startDate, paymentNum, paymentsPerYear);

            // interest = balance * (yearlyRate / paymentsPerYear)
            decimal periodicRate = yearlyRateDecimal / paymentsPerYear;
            decimal interest = balance * periodicRate;

            // principal = payment - interest
            decimal principal = paymentPerPeriod - interest;

            // Final payment safety: avoid negative balance due to rounding
            if (principal > balance)
            {
                principal = balance;
            }

            decimal actualPaymentThisLine = principal + interest;

            balance -= principal;
            if (balance < 0.005m) balance = 0m; // tiny rounding cleanup

            totalPaid += actualPaymentThisLine;
            totalInterest += interest;

            Console.WriteLine($"{paymentNum}\t\t{payDate.ToString("M/d/yyyy")}\t{actualPaymentThisLine.ToString("C", culture)}\t{interest.ToString("C", culture)}\t{principal.ToString("C", culture)}\t{balance.ToString("C", culture)}");
        }

        Console.WriteLine("\n-----------------------------------------------");
        Console.WriteLine($"Total Payment:  {totalPaid.ToString("C", culture)}");
        Console.WriteLine($"Total Interest: {totalInterest.ToString("C", culture)}");
        Console.WriteLine("-----------------------------------------------");

        Console.WriteLine("\nDone. Press ENTER to exit.");
        Console.ReadLine();
    }

    // PMT / periodic payment calculation:
    // P = (Pv * R) / [1 - (1 + R)^(-n)]
    static decimal CalculatePaymentPerPeriod(decimal presentValue, decimal annualRateDecimal, int paymentsPerYear, int totalPayments)
    {
        if (totalPayments <= 0) return 0m;

        decimal r = annualRateDecimal / paymentsPerYear;

        // If rate is 0%, payment is just principal / number of payments.
        if (r == 0m)
        {
            return presentValue / totalPayments;
        }

        // Use double for exponent math, then convert back to decimal.
        double rd = (double)r;
        double denom = 1.0 - Math.Pow(1.0 + rd, -totalPayments);
        double p = ((double)presentValue * rd) / denom;

        return (decimal)p;
    }

    // Adds a payment period to the start date.
    // If paymentsPerYear == 12: monthly (AddMonths)
    // If it divides evenly into 12 (e.g., 6, 4, 3, 2, 1): uses months.
    // Otherwise: approximates by days (365 / paymentsPerYear).
    static DateTime AddPaymentPeriod(DateTime startDate, int paymentNum, int paymentsPerYear)
    {
        if (paymentsPerYear > 0 && 12 % paymentsPerYear == 0)
        {
            int monthsPerPayment = 12 / paymentsPerYear;
            return startDate.AddMonths(monthsPerPayment * paymentNum);
        }

        // Fallback: approximate period length in days
        double daysPerPayment = 365.0 / paymentsPerYear;
        return startDate.AddDays(daysPerPayment * paymentNum);
    }

    static decimal ReadDecimalInRange(string prompt, decimal min, decimal max)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value) ||
                decimal.TryParse(input, NumberStyles.Number, CultureInfo.CurrentCulture, out value))
            {
                if (value >= min && value <= max)
                    return value;
            }

            Console.WriteLine($"Invalid input. Enter a number between {min} and {max}.");
        }
    }

    static int ReadIntInRange(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int value))
            {
                if (value >= min && value <= max)
                    return value;
            }

            Console.WriteLine($"Invalid input. Enter an integer between {min} and {max}.");
        }
    }
}
