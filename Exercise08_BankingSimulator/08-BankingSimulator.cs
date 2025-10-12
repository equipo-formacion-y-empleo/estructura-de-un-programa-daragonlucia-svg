using System.Globalization;

double balance = 0.0;

void Deposit(double amount)
{
    balance += amount;
}

void Withdraw(double amount)
{
    balance -= amount;
}

void ApplyInterest(double interestRate)
{
    balance *= interestRate;
}

void ApplyCommission(double commissionRate)
{
    balance /= commissionRate;
}

balance = double.Parse(args.Length > 0 ? args[0] : "1000.0", CultureInfo.InvariantCulture);
Console.WriteLine($"Saldo inicial: {balance:F2}");


Deposit(double.Parse(args.Length > 1 ? args[1] : "250.50",CultureInfo.InvariantCulture));
Console.WriteLine($"Después del depósito 1: {balance:F2}");


Deposit(double.Parse(args.Length > 2 ? args[2] : "100.0",CultureInfo.InvariantCulture));
Console.WriteLine($"Después del depósito 2: {balance:F2}");


Withdraw(double.Parse(args.Length > 3 ? args[3] : "75.25",CultureInfo.InvariantCulture));
Console.WriteLine($"Después del retiro 1: {balance:F2}");


Withdraw(double.Parse(args.Length > 4 ? args[4] : "50.0",CultureInfo.InvariantCulture));
Console.WriteLine($"Después del retiro 2: {balance:F2}");


ApplyInterest(double.Parse(args.Length > 5 ? args[5] : "1.02",CultureInfo.InvariantCulture));
Console.WriteLine($"Después de intereses: {balance:F2}");


ApplyCommission(double.Parse(args.Length > 6 ? args[6] : "1.01",CultureInfo.InvariantCulture));
Console.WriteLine($"Saldo tras comisiones: {balance:F2}");