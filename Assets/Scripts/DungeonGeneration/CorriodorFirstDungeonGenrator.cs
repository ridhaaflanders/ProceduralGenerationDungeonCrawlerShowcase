using System;
using Pathfinding;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CorriodorFirstDungeonGenrator : SimpleRandomWalkDungeonGenerator
{
    [SerializeField]int corridorLength = 14, corridorCount = 5;
    [SerializeField][Range(0.1f,1)] float roomPercent = 0.8f;
    [SerializeField]int corridorMultiplier = 0;
    [SerializeField]AstarPath pathfinding;
    public static CorriodorFirstDungeonGenrator instance;
    public bool generating = false;

    private void Awake() {
        instance = this;
    }

    protected override void RunProceduralGeneration()
    {
       CorridorFirstGeneration();
    }

    private void CorridorFirstGeneration()
    {
        generating = true;
        roomsList.Clear();
        HashSet<Vector2Int> floorPositions = new();
        HashSet<Vector2Int> potentialRooms = new();

        List<List<Vector2Int>> corridors = CreateCorridors(floorPositions, potentialRooms);

        HashSet<Vector2Int> roomPositions = CreateRooms(potentialRooms);

        List<Vector2Int> deadEnds = FindAllDeadEnds(floorPositions);

        CreateRoomsAtDeadEnds(deadEnds, roomPositions);

        floorPositions.UnionWith(roomPositions);

        if(corridorMultiplier > 0)
        {
            for (int x = 0; x < corridorMultiplier; x++)
            {
                for (int i = 0; i < corridors.Count; i++)
                {
                    corridors[i] = IncreaseCorridorSize(corridors[i]);
                    floorPositions.UnionWith(corridors[i]);
                }  
            }
        }
        
        GridGraph s = pathfinding.graphs[0] as GridGraph;
        s.center = (Vector3)(Vector2)floorPositions.ToArray()[floorPositions.Count/2];
        pathfinding.graphs[0] = s;
  
        tilemapVisulizer.PaintFloorTiles(floorPositions);
        WallGenerator.CreateWalls(floorPositions, tilemapVisulizer);

        
        onFinishedGeneration?.Invoke();
    }

    private List<Vector2Int> IncreaseCorridorSize(List<Vector2Int> corridor)
    {
        List<Vector2Int> newCorridor = new();
        Vector2Int previewDirection = Vector2Int.zero;
        for (int i = 1; i < corridor.Count; i++)
        {
            Vector2Int directionFromCell = corridor[i] - corridor[i - 1];
            if(previewDirection != Vector2Int.zero && directionFromCell != previewDirection)
            {
                //handle corner
                for (int x = -1; x < 2; x++)
                {
                    for (int y = -1; y < 2; y++)
                    {
                        newCorridor.Add(corridor[i - 1] + new Vector2Int(x,y));
                    }
                }
                previewDirection = directionFromCell;
            }
            else
            {
                //add single cell
                Vector2Int newCorridorTileOffset = GetDirection90(directionFromCell);
                newCorridor.Add(corridor[i - 1]);
                newCorridor.Add(corridor[i - 1] + newCorridorTileOffset);
            }    
        }
        return newCorridor;
    }

    private Vector2Int GetDirection90(Vector2Int direction)
    {
        if(direction == Vector2Int.up)
            return Vector2Int.right;
        if(direction == Vector2Int.right)
            return Vector2Int.down;
        if(direction == Vector2Int.down)
            return Vector2Int.left;
        if(direction == Vector2Int.left)
            return Vector2Int.up;

        return Vector2Int.zero;
    }

    private void CreateRoomsAtDeadEnds(List<Vector2Int> deadEnds, HashSet<Vector2Int> roomPositions)
    {
        foreach (var position in deadEnds)
        {
            if(!roomPositions.Contains(position))
            {
                var room = RunRandomWalk(randomWalkParameters, position);
                SaveRoom(position, room);
                roomPositions.UnionWith(room);
            }
        }
    }

    private List<Vector2Int> FindAllDeadEnds(HashSet<Vector2Int> floorPositions)
    {
        List<Vector2Int> deadEnds = new();

        foreach (var position in floorPositions)
        {
            int neighborCount = 0;
            foreach (var direction in Direction2d.cardinalDirectionList)
            {
                if(floorPositions.Contains(position + direction))
                    neighborCount++;
            }
            if(neighborCount == 1)
                deadEnds.Add(position);
        }
        return deadEnds;
    }

    private HashSet<Vector2Int> CreateRooms(HashSet<Vector2Int> potentialRooms)
    {
        HashSet<Vector2Int> roomPositions = new();
        int roomCount = Mathf.RoundToInt(potentialRooms.Count * roomPercent);

        List<Vector2Int> roomsToCreate = potentialRooms.OrderBy(x => Guid.NewGuid()).Take(roomCount).ToList();

        foreach (var item in roomsToCreate)
        {
            var roomFloor = RunRandomWalk(randomWalkParameters, item);
            SaveRoom(item, roomFloor);
            roomPositions.UnionWith(roomFloor);
        }
        return roomPositions;
    }

    private void SaveRoom(Vector2Int roomPosition, HashSet<Vector2Int> roomFloor)
    {
        Room r = new Room(roomPosition, roomFloor);
        if(!roomsList.Contains(r))
            roomsList.Add(r);
    }

    private List<List<Vector2Int>> CreateCorridors(HashSet<Vector2Int> floorPositions, HashSet<Vector2Int> potentialRooms)
    {
        var currentPos = startPos;
        potentialRooms.Add(currentPos);
        List<List<Vector2Int>> corridors = new();

        for (int i = 0; i < corridorCount; i++)
        {
            var path = ProceduralGenerationAlgorithms.RandomWalkCorridor(currentPos, corridorLength);
            corridors.Add(path);
            currentPos = path[path.Count - 1];
            potentialRooms.Add(currentPos);
            floorPositions.UnionWith(path);
        }
        corrPos = new HashSet<Vector2Int>(floorPositions);
        return corridors;
    }

    public void Scan()
    {
        StartCoroutine(S());
    }

    System.Collections.IEnumerator S()
    {
        yield return new WaitForSeconds(2);
        pathfinding.Scan();
        generating = false;
    }
}
