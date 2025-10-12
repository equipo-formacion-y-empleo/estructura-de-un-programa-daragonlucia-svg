using System.Runtime;
decimal originalValue = decimal.Parse(args.Length > 0 ? args[0] : "23.89");
int targetInt = int.Parse(args.Length > 1 ? args[1] : "17");

double DemoImplicitConversions(int targetInt)
{
    double converted = targetInt;
    return converted;
}

int DemoExplicitConversions(decimal originalValue)
{
    return (int)originalValue;
}


Console.WriteLine($"Conversión explícita a int: {DemoExplicitConversions(originalValue)}");
Console.WriteLine($"Conversión implícita a double: {DemoImplicitConversions(targetInt):F1}");
