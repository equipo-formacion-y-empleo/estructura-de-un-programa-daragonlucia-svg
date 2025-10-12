double ConvertTemperatures(double celsius)
{
    double fahrenheit = (celsius * 9 / 5) + 32;
    return fahrenheit;
}

double celsius = double.Parse(args.Length > 0 ? args[0] : "25");

Console.WriteLine($"{ConvertTemperatures(celsius):F2}°F");