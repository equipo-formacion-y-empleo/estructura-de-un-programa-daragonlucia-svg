using System;

void JulianToGregorian(double julianDay)
{
    Console.WriteLine($"Fecha juliana: {julianDay: F0}");

    double J = julianDay + 0.5;
    int z = (int)Math.Floor(J);
    double F = J - z;

    int A;
    if (z < 2299161)
    {
        A = z;
    }
    else
    {
        int alpha = (int)((z - 1867216.35) / 36524.25);
        A = z + 1 + alpha - alpha / 4;
    }

    int B = A + 1524;
    int C = (int)((B - 122.1) / 365.25);
    int D = (int)(365.25 * C);
    int E = (int)((B - D) / 30.6001);

    int day = B - D - (int)(30.6001 * E) + (int)F;
    int month = (E < 14) ? E - 1 : E - 13;
    int year = (month > 2) ? C - 4716 : C - 4715;

    Console.WriteLine($"Fecha gregoriana: {day}/{month}/ {year}");
}



// Obtener argumentos de línea de comandos
double julianDay = args.Length > 0 ? double.Parse(args[0]) : 2451545;

// Convertir fecha juliana a gregoriana
JulianToGregorian(julianDay);