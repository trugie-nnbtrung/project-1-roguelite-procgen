using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DungeonGenerator_CorridorGenerator : DungeonGenerator {
    [SerializeField] private int corridorLength, corridorCount;
    [SerializeField] [Range(0.1f, 1f)] private float roomPercent;

    protected override void Generate() {
        GenerateCorridorFirst();
    }

    private void GenerateCorridorFirst() {
        HashSet<Vector2Int> floorPos = new HashSet<Vector2Int>();
        HashSet<Vector2Int> potentialRoomPos = new HashSet<Vector2Int>();

        CreateCorridors(floorPos, potentialRoomPos);
        HashSet<Vector2Int> roomPos = CreateRooms(potentialRoomPos);
        floorPos.UnionWith(roomPos);

        tilemapVisualizer.PaintFloorTiles(floorPos);
        Dungeon_WallGenerator.CreateWalls(floorPos, tilemapVisualizer);
    }

    private HashSet<Vector2Int> CreateRooms(HashSet<Vector2Int> potentialRoomPos) {
        HashSet<Vector2Int> roomPos = new HashSet<Vector2Int>();

        int roomToCreate_count = Mathf.RoundToInt(potentialRoomPos.Count * roomPercent);
        // Sorts by randomly-assigned IDs then takes roomToCreate_count rooms to generate
        List<Vector2Int> roomToCreate = potentialRoomPos.
            OrderBy(x => Guid.NewGuid()).
            Take(roomToCreate_count).
            ToList();

        foreach (var room_pos in roomToCreate) {
            var roomFloor = RunRandomWalk(rwParams, room_pos);
            roomPos.UnionWith(roomFloor);
        }
        return roomPos;
    }

    /// <summary>
    /// Spawns corridors. Also has a chance to spawn rooms at startPos and the end of each corridor.
    /// </summary>
    /// <param name="floorPos"></param>
    /// <param name="potentialRoomPos"></param>
    private void CreateCorridors(HashSet<Vector2Int> floorPos, HashSet<Vector2Int> potentialRoomPos) {
        var curPos = startPos;
        potentialRoomPos.Add(curPos);
        for (int i = 0; i < corridorCount; i++) {
            var corridor = ProcGenAlgo_RandomWalk.RandomWalk_Corridor(curPos, corridorLength);
            curPos = corridor[corridor.Count - 1];
            potentialRoomPos.Add(curPos);
            floorPos.UnionWith(corridor);
        }
    }
}
