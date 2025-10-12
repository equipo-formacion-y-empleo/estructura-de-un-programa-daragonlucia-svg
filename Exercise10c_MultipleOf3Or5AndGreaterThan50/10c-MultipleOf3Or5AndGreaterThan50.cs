using System;

bool MultipleOf3Or5AndGreaterThan50(int number)
{
    // retorno true su es multiplo de 3 o multiplo de 5 y mayor que 50
    return number % 3 == 0 || (number % 5 == 0 && number > 50);
}

// Obtener argumentos de línea de comandos
int number = args.Length > 0 ? int.Parse(args[0]) : 55;

// Probar la función
bool result = MultipleOf3Or5AndGreaterThan50(number);

// Mostrar resultado
Console.WriteLine($"¿{number} es múltiplo de 3 o (5 y >50)? {result}");