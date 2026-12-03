using System;
using System.Collections.Generic;
 
namespace FirstDungeonMap.Core.Maps;
 
public static class DungeonMap
{
    public static char[,] Create(int width, int height)
    {
        if (width < 3 || height < 3)
        {
            throw new ArgumentException(
                "Mapa musi mieć minimum 3 kolumny i 3 wiersze.");
        }
 
        char[,] map = new char[height, width];
 
        for (int y = 0; y < map.GetLength(0); y++)
        {
            for (int x = 0; x < map.GetLength(1); x++)
            {
                if (y == 0 || y == height - 1 ||
                    x == 0 || x == width - 1)
                    map[y, x] = '#';
                else
                    map[y, x] = '.';
            }
        }
 
        return map;
    }
 
    public static char[,] CreateSample()
    {
        char[,] map = Create(12, 7);
 
        map[1, 10] = '>';
        map[4, 8] = '$';
 
        map[2, 3] = '#';
        map[3, 3] = '#';
        map[4, 3] = '#';
 
        return map;
    }
 
    public static bool IsInside(char[,] map, int x, int y)
    {
        return x >= 0 && x < map.GetLength(1) &&
               y >= 0 && y < map.GetLength(0);
    }
 
    public static bool IsWalkable(char[,] map, int x, int y)
    {
        return IsInside(map, x, y) && map[y, x] != '#';
    }
 
    public static int CountSymbol(char[,] map, char symbol)
    {
        int count = 0;
 
        for (int y = 0; y < map.GetLength(0); y++)
        {
            for (int x = 0; x < map.GetLength(1); x++)
            {
                if (map[y, x] == symbol)
                    count++;
            }
        }
 
        return count;
    }
 
    public static bool TryFindSymbol(
        char[,] map,
        char symbol,
        out int foundX,
        out int foundY)
    {
        foundX = -1;
        foundY = -1;
 
        for (int y = 0; y < map.GetLength(0); y++)
        {
            for (int x = 0; x < map.GetLength(1); x++)
            {
                if (map[y, x] == symbol)
                {
                    foundX = x;
                    foundY = y;
                    return true;
                }
            }
        }
 
        return false;
    }
 
    public static bool IsValid(
        char[,] map,
        int playerX,
        int playerY,
        out List<string> errors)
    {
        errors = new List<string>();
 
        int exits = CountSymbol(map, '>');
        int treasures = CountSymbol(map, '$');
 
        if (exits == 0)
            errors.Add("Brak wyjścia.");
 
        if (exits > 1)
            errors.Add("Więcej niż jedno wyjście.");
 
        if (treasures == 0)
            errors.Add("Brak skarbów.");
 
        if (!IsInside(map, playerX, playerY))
            errors.Add("Gracz znajduje się poza mapą.");
        else if (map[playerY, playerX] == '#')
            errors.Add("Gracz znajduje się na ścianie.");
 
        return errors.Count == 0;
    }
 
    public static bool IsValid(
        char[,] map,
        int playerX,
        int playerY)
    {
        return IsValid(
            map,
            playerX,
            playerY,
            out List<string> errors);
    }
}
 

