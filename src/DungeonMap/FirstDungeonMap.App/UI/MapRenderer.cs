 
using System;
 
namespace FirstDungeonMap.App.UI;
 
public static class MapRenderer
{
    // Wyświetlanie mapy z graczem
    public static void Print(
        char[,] map,
        int playerX = -1,
        int playerY = -1)
    {
        for (int y = 0; y < map.GetLength(0); y++)
        {
            for (int x = 0; x < map.GetLength(1); x++)
            {
                if (x == playerX && y == playerY)
                {
                    Console.Write('@');
                }
                else
                {
                    Console.Write(map[y, x]);
                }
            }
 
            Console.WriteLine();
        }
    }
 
    // Wyświetlanie legendy
    public static void PrintLegend()
    {
        Console.WriteLine("Legenda tutaj:");
        Console.WriteLine("# - ściana");
        Console.WriteLine(". - podłoga");
        Console.WriteLine("$ - skarb");
        Console.WriteLine("> - wyjście");
        Console.WriteLine("@ - gracz");
    }
}
 