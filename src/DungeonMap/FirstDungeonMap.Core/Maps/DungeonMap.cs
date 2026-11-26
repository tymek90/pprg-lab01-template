namespace FirstDungeonMap.Core.Maps;

public static class DungeonMap
{
    public static char[,] Create(int width, int height)
    {
        char[,] map = new char[height, width];

       if (width < 3 || height < 3)
{
    throw new ArgumentException("Mapa musi mieć minimum 3 kolumny i 3 wiersze.");
}

for (int numerWiersza = 0; numerWiersza < map.GetLength(0); numerWiersza++)
{
    for (int numerKolumny = 0; numerKolumny < map.GetLength(1); numerKolumny++)
    {
        if (numerWiersza == 0 ||
            numerWiersza == height - 1 ||
            numerKolumny == 0 ||
            numerKolumny == width - 1)
        {
            map[numerWiersza, numerKolumny] = '#';
        }
        else
        {
            map[numerWiersza, numerKolumny] = '.';
        }
    }
}

return map;
    }

    public static char[,] CreateSample()
    {
        char[,] map = Create(12, 7);
        map[1, 10] = '>';
        map[3, 4] = '#';
        map[3, 5] = '#';
        map[4, 8] = '$';
        return map;
    }

    public static bool IsInside(char[,] map, int x, int y)
    {
        // TODO: sprawdź cztery granice przed odczytem map[y, x].
        return false;
    }

    public static bool IsWalkable(char[,] map, int x, int y)
    {
        // TODO: pole jest dostępne, gdy leży na mapie i nie jest ścianą.
        return false;
    }

    public static int CountSymbol(char[,] map, char symbol)
    {
        // TODO: policz wystąpienia symbolu na całej mapie.
        return 0;
    }

    public static bool TryFindSymbol(char[,] map, char symbol, out int foundX, out int foundY)
    {
        // TODO: zwróć współrzędne pierwszego wystąpienia.
        foundX = -1;
        foundY = -1;
        return false;
    }
}
