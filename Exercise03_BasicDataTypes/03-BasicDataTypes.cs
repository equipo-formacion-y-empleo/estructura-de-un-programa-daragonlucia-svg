void DemoBasicDataTypes()
{
    int entero = 10;
    double decimalNum = 3.14;
    float flotante = 2.5f;
    char caracter = 'A';
    bool booleano = true;
    string texto = "Hola";

    Console.WriteLine($"Entero: {entero}");
    Console.WriteLine($"Double: {decimalNum}");
    Console.WriteLine($"Float: {flotante}");
    Console.WriteLine($"Char: {caracter}");
    Console.WriteLine($"Booleano: {booleano}");
    Console.WriteLine($"String: {texto}");
}

void ShowDataTypeSizes()
{
    Console.WriteLine($"Tamañp de int: {sizeof(int)} bytes");
    Console.WriteLine($"Tamaño de double: {sizeof(double)} bytes");
    Console.WriteLine($"Tamaño de float: {sizeof(float)} bytes");
    Console.WriteLine($"Tamaño de char: {sizeof(char)} bytes");
    Console.WriteLine($"Tamaño de booleano: {sizeof(bool)} bytes");
}

DemoBasicDataTypes();
ShowDataTypeSizes();
