using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class WallGenerator 
{
    public static void CreateWalls(HashSet<Vector2Int> floorPositions, TilemapVisulizer tilemapVisulizer)
    {
        var basicWallPositions = FindWallsInDirections(floorPositions, Direction2d.cardinalDirectionList);
        var cornerWallPositions = FindWallsInDirections(floorPositions, Direction2d.diagonalDirectionList);
        CreateBasicWalls(tilemapVisulizer, basicWallPositions, floorPositions);
        CreateCornerWalls(tilemapVisulizer, cornerWallPositions, floorPositions);
    }

    private static void CreateCornerWalls(TilemapVisulizer tilemapVisulizer, HashSet<Vector2Int> cornerWallPositions, HashSet<Vector2Int> floorPositions)
    {
        foreach (var pos in cornerWallPositions)
        {
            string neighbors = "";
            foreach (var direction in Direction2d.eigthDirectionList)
            {
                var neighborPostition = pos + direction;
                if(floorPositions.Contains(neighborPostition))
                    neighbors += "1";
                else
                    neighbors += "0";
            }
            tilemapVisulizer.PaintSingleCornerWall(pos, neighbors);
        }
    }

    private static void CreateBasicWalls(TilemapVisulizer tilemapVisulizer, HashSet<Vector2Int> basicWallPositions, HashSet<Vector2Int> floorPositions)
    {
        foreach (var pos in basicWallPositions)
        {
            string neighbors = "";
            foreach (var direction in Direction2d.cardinalDirectionList)
            {
                var neighborPostition = pos + direction;
                if(floorPositions.Contains(neighborPostition))
                    neighbors += "1";
                else
                    neighbors += "0";
            }
            tilemapVisulizer.PaitSingleBasicWall(pos, neighbors);
        }
    }

    private static HashSet<Vector2Int> FindWallsInDirections(HashSet<Vector2Int> floorPositions, List<Vector2Int> directionList)
    {
        HashSet<Vector2Int> wallPositions = new();
        foreach (var position in floorPositions)
        {
            foreach (var direction in directionList)
            {
                var neighborPostition = position + direction;
                if(!floorPositions.Contains(neighborPostition))
                    wallPositions.Add(neighborPostition);
            }
        }
        return wallPositions;
    }
}
