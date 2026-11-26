using FirstDungeonMap.App.UI;
using FirstDungeonMap.Core.Maps;

namespace FirstDungeonMap.App;

public static class Program
{
    private const int PlayerX = 2;
    private const int PlayerY = 2;

    public static void Main()
    {
        Console.WriteLine("=== PIERWSZA MAPA LOCHU ===");
        Console.WriteLine("Wybierz zadanie 1–7:");

        if (!int.TryParse(Console.ReadLine(), out int taskNumber) || taskNumber < 1 || taskNumber > 7)
        {
            Console.WriteLine("Niepoprawny numer zadania.");
            return;
        }

        switch (taskNumber)
        {
            case 1: Task1(); break;
            case 2: Task2(); break;
            case 3: Task3(); break;
            case 4: Task4(); break;
            case 5: Task5(); break;
            case 6: Task6(); break;
            case 7: Task7(); break;
        }
    }

private static void Task1()
{
    char[,] mapa =
    {
        { '#', '#', '#', '#', '#' },
        { '#', '.', '.', '>', '#' },
        { '#', '.', '.', '.', '#' },
        { '#', '#', '#', '#', '#' }
    };

    
    for (int numerWiersza = 0; numerWiersza < mapa.GetLength(0); numerWiersza++)
    {
        for (int numerKolumny = 0; numerKolumny < mapa.GetLength(1); numerKolumny++)
        {
            Console.Write(mapa[numerWiersza, numerKolumny]);
        }

        Console.WriteLine();
    }

    
    Console.WriteLine();
    Console.WriteLine("Liczba wszystkich pol: " + mapa.Length);
    Console.WriteLine("Liczba wierszy: " + mapa.GetLength(0));
    Console.WriteLine("Liczba kolumn: " + mapa.GetLength(1));
    Console.WriteLine("Symbol na pozycji (3, 1): " + mapa[1, 3]);
}

  private static void Task2()
{
    int szerokoscMapy = 12;
    int wysokoscMapy = 7;

    char[,] mapa = new char[wysokoscMapy, szerokoscMapy];

    
    for (int numerWiersza = 0; numerWiersza < mapa.GetLength(0); numerWiersza++)
    {
        for (int numerKolumny = 0; numerKolumny < mapa.GetLength(1); numerKolumny++)
        {
            if (numerWiersza == 0 ||
                numerWiersza == wysokoscMapy - 1 ||
                numerKolumny == 0 ||
                numerKolumny == szerokoscMapy - 1)
            {
                mapa[numerWiersza, numerKolumny] = '#';
            }
            else
            {
                mapa[numerWiersza, numerKolumny] = '.';
            }
        }
    }

    MapRenderer.Print(mapa);
}

    private static void Task3()
    {
        char[,] map = DungeonMap.Create(12, 7);
        // TODO: dodaj wyjście, skarb i przeszkody.
        MapRenderer.Print(map);
    }

    private static void Task4()
    {
        char[,] map = DungeonMap.CreateSample();
        // TODO: wyświetl '@' jako nakładkę, nie zapisując go do mapy.
        MapRenderer.Print(map, PlayerX, PlayerY);
    }

    private static void Task5()
    {
        char[,] map = DungeonMap.CreateSample();
        int[,] coordinates = { { 2, 2 }, { 0, 0 }, { 20, 3 }, { 10, 5 } };

        for (int i = 0; i < coordinates.GetLength(0); i++)
        {
            int x = coordinates[i, 0];
            int y = coordinates[i, 1];
            Console.WriteLine($"({x}, {y}) -> wewnątrz: {DungeonMap.IsInside(map, x, y)}, dostępne: {DungeonMap.IsWalkable(map, x, y)}");
        }
    }

    private static void Task6()
    {
        char[,] map = DungeonMap.CreateSample();
        MapRenderer.Print(map, PlayerX, PlayerY);
        Console.WriteLine("TODO: uzupełnij raport mapy.");
    }

    private static void Task7()
    {
        char[,] map = DungeonMap.CreateSample();
        // TODO: zaprojektuj własną mapę projektu.
        MapRenderer.Print(map, PlayerX, PlayerY);
        MapRenderer.PrintLegend();
    }
}
