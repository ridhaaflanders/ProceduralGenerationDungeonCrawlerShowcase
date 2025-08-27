using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
public class SimpleRandomWalkDungeonGenerator : AbstractDungeonGenerator
{
    [SerializeField]protected SimpleRandomWalkSO randomWalkParameters;
    public List<Room> roomsList = new();
    public HashSet<Vector2Int> floorPos, corrPos;
    public UnityEvent onFinishedGeneration;

    protected override void RunProceduralGeneration()
    {
        HashSet<Vector2Int> floorPositions = RunRandomWalk(randomWalkParameters, startPos);
        tilemapVisulizer.Clear();
        tilemapVisulizer.PaintFloorTiles(floorPositions);
        WallGenerator.CreateWalls(floorPositions, tilemapVisulizer);
    }

    protected HashSet<Vector2Int> RunRandomWalk(SimpleRandomWalkSO so, Vector2Int position)
    {
        var currentPos = position;
        HashSet<Vector2Int> floorPositions = new();
        for (int i = 0; i < so.iterations; i++)
        {
            var path = ProceduralGenerationAlgorithms.SimpleRandomWalk(currentPos, so.walkLength);
            floorPositions.UnionWith(path);
            if(so.startRandomEachIteration)
                currentPos = floorPositions.ElementAt(UnityEngine.Random.Range(0, floorPositions.Count));
        }
        return floorPositions;
    }
}
