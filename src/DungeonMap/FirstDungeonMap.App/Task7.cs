using System;
using FirstDungeonMap.Core.Maps;
using FirstDungeonMap.App.UI;
 
namespace FirstDungeonMap.App;
 
public static class Task7
{
    public static void Run()
    {
        Console.WriteLine("=== ZADANIE 7: KARTOGRAF LOCHU ===");
 
        // Tworzenie mapy
        char[,] map = DungeonMap.Create(20, 10);
 
        // Wewnętrzna ściana z przejściem
        for (int y = 2; y <= 7; y++)
        {
            if (y != 4)
            {
                map[y, 7] = '#';
            }
        }
 
        // Wyjście i skarby
        map[1, 18] = '>';
        map[2, 4] = '$';
        map[6, 15] = '$';
 
        // Pozycja gracza przechowywana osobno
        int playerX = 2;
        int playerY = 7;
 
        // Wyświetlanie mapy
        Console.WriteLine("\n=== MAPA LOCHU ===");
        MapRenderer.Print(map, playerX, playerY);
        MapRenderer.PrintLegend();
 
        // Raport
        int height = map.GetLength(0);
        int width = map.GetLength(1);
 
        Console.WriteLine("\n=== WIELKI RAPORT MAPY ===");
        Console.WriteLine($"Szerokość: {width}");
        Console.WriteLine($"Wysokość: {height}");
        Console.WriteLine($"Liczba wszystkich pól: {map.Length}");
        Console.WriteLine($"Ściany (#): {DungeonMap.CountSymbol(map, '#')}");
        Console.WriteLine($"Podłoga (.): {DungeonMap.CountSymbol(map, '.')}");
        Console.WriteLine($"Skarby ($): {DungeonMap.CountSymbol(map, '$')}");
        Console.WriteLine($"Wyjścia (>): {DungeonMap.CountSymbol(map, '>')}");
        Console.WriteLine("Gracz (@): 1 (wyświetlany osobno)");
        Console.WriteLine($"Pozycja gracza: X={playerX}, Y={playerY}");
        Console.WriteLine($"Pole pod graczem: {map[playerY, playerX]}");
        Console.WriteLine(
            $"Pozycja gracza jest przechodnia: {DungeonMap.IsWalkable(map, playerX, playerY)}");
 
        if (DungeonMap.TryFindSymbol(map, '>', out int exitX, out int exitY))
        {
            Console.WriteLine($"Pozycja wyjścia: X={exitX}, Y={exitY}");
        }
 
        // Walidacja mapy
        Console.WriteLine("\n=== WALIDACJA MAPY ===");
 
        if (DungeonMap.IsValid(map, playerX, playerY, out var errors))
        {
            Console.WriteLine("Mapa jest poprawna.");
        }
        else
        {
            foreach (string error in errors)
            {
                Console.WriteLine("- " + error);
            }
        }
 
        // Testy współrzędnych
        Console.WriteLine("\n=== TESTY WSPÓŁRZĘDNYCH ===");
 
        TestCoordinate(map, 0, 0);
        TestCoordinate(map, playerX, playerY);
        TestCoordinate(map, exitX, exitY);
        TestCoordinate(map, -1, 2);
        TestCoordinate(map, width, 2);
        TestCoordinate(map, 2, height);
 
        // Test mapy bez wyjścia
        Console.WriteLine("\n=== TEST BRAKU WYJŚCIA ===");
 
        char[,] noExitMap = (char[,])map.Clone();
        noExitMap[1, 18] = '.';
 
        Console.WriteLine(
            $"Mapa bez wyjścia poprawna: {DungeonMap.IsValid(noExitMap, playerX, playerY)}");
 
        // Test dwóch wyjść
        Console.WriteLine("\n=== TEST DWÓCH WYJŚĆ ===");
 
        char[,] twoExitsMap = (char[,])map.Clone();
        twoExitsMap[2, 18] = '>';
 
        Console.WriteLine(
            $"Mapa z dwoma wyjściami poprawna: {DungeonMap.IsValid(twoExitsMap, playerX, playerY)}");
 
        // Test braku skarbów
        Console.WriteLine("\n=== TEST BRAKU SKARBÓW ===");
 
        char[,] noTreasuresMap = (char[,])map.Clone();
 
        for (int y = 0; y < noTreasuresMap.GetLength(0); y++)
        {
            for (int x = 0; x < noTreasuresMap.GetLength(1); x++)
            {
                if (noTreasuresMap[y, x] == '$')
                {
                    noTreasuresMap[y, x] = '.';
                }
            }
        }
 
        Console.WriteLine(
            $"Mapa bez skarbów poprawna: {DungeonMap.IsValid(noTreasuresMap, playerX, playerY)}");
 
        // Test gracza poza mapą
        Console.WriteLine("\n=== TEST GRACZA POZA MAPĄ ===");
 
        Console.WriteLine(
            $"Mapa z graczem poza mapą poprawna: {DungeonMap.IsValid(map, -1, 2)}");
 
        // Test gracza na ścianie
        Console.WriteLine("\n=== TEST GRACZA NA ŚCIANIE ===");
 
        Console.WriteLine(
            $"Mapa z graczem na ścianie poprawna: {DungeonMap.IsValid(map, 7, 3)}");
 
        // Test, czy gracz nie zastępuje pola mapy
        Console.WriteLine("\n=== TEST POZYCJI GRACZA ===");
 
        Console.WriteLine(
            $"Pole pod graczem nie jest @: {map[playerY, playerX] != '@'}");
 
        // Pobranie współrzędnych od użytkownika
        Console.WriteLine("\n=== SPRAWDZANIE WSPÓŁRZĘDNYCH ===");
 
        Console.Write("Podaj X: ");
        bool validX = int.TryParse(Console.ReadLine(), out int xInput);
 
        Console.Write("Podaj Y: ");
        bool validY = int.TryParse(Console.ReadLine(), out int yInput);
 
        if (validX && validY && DungeonMap.IsInside(map, xInput, yInput))
        {
            Console.WriteLine(
                $"Pole ({xInput}, {yInput}) zawiera symbol: {map[yInput, xInput]}");
        }
        else
        {
            Console.WriteLine(
                "Podane współrzędne są nieprawidłowe lub znajdują się poza mapą.");
        }
    }
 
    // Bezpieczne sprawdzanie współrzędnych
    private static void TestCoordinate(char[,] map, int x, int y)
    {
        Console.Write($"Współrzędne ({x}, {y}): ");
 
        if (DungeonMap.IsInside(map, x, y))
        {
            Console.WriteLine($"Pole zawiera: {map[y, x]}");
        }
        else
        {
            Console.WriteLine("Poza mapą.");
        }
    }
}