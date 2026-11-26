namespace FirstDungeonMap.App.UI;

public static class MapRenderer
{
    public static void Print(char[,] mapa, int pozycjaGraczaX = -1, int pozycjaGraczaY = -1)
    {
        // Przechodzimy przez wszystkie wiersze mapy.
        for (int numerWiersza = 0; numerWiersza < mapa.GetLength(0); numerWiersza++)
        {
            // Przechodzimy przez wszystkie kolumny mapy.
            for (int numerKolumny = 0; numerKolumny < mapa.GetLength(1); numerKolumny++)
            {
                // Sprawdzamy, czy na tym polu znajduje się gracz.
                if (numerKolumny == pozycjaGraczaX && numerWiersza == pozycjaGraczaY)
                {
                    Console.Write('@');
                }
                else
                {
                    Console.Write(mapa[numerWiersza, numerKolumny]);
                }
            }

            // Przechodzimy do następnego wiersza.
            Console.WriteLine();
        }
    }

    public static void PrintLegend()
    {
        Console.WriteLine("Legenda: # ściana | . podłoga | @ gracz | > wyjście | $ skarb");
    }
}