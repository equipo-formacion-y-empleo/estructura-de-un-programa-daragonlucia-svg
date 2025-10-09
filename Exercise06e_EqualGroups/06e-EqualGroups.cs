bool EqualGroups(int totalElements, int groupSize)
{
    if (groupSize == 0) return false;
    return totalElements % groupSize == 0;
}

int totalElements = int.Parse(args.Length > 0 ? args[0] : "20");
int groupSize = int.Parse(args.Length > 1 ? args[1] : "5");

Console.WriteLine($"¿{totalElements} se puede dividir en grupos de {groupSize}? {EqualGroups(totalElements, groupSize)}");