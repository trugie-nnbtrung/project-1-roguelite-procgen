using System.Collections.Generic;
using UnityEngine;

public class DungeonGenerator_RoomFirst : DungeonGenerator {

    [SerializeField] private int minRoomWidth, minRoomHeight;
    [SerializeField] private int dungeonWidth, dungeonHeight;
    [SerializeField] [Range(0,10)] private int offset;
    [SerializeField] private bool randomWalkRooms = false;

    protected override void Generate() {
        CreateRooms();
    }

    private void CreateRooms() {
        var roomList = ProcGenAlgo_BSP.BSP(new BoundsInt(
            (Vector3Int)startPos, new Vector3Int(dungeonWidth, dungeonHeight, 0)),
            minRoomWidth, minRoomHeight);

        HashSet<Vector2Int> floorPos = new HashSet<Vector2Int>();
        floorPos = CreateSimpleRooms(roomList);

        List<Vector2Int> roomCenterList = new List<Vector2Int>();
        foreach (var room in roomList) {
            roomCenterList.Add((Vector2Int)Vector3Int.RoundToInt(room.center));
        }

        HashSet<Vector2Int> corridors = ConnectRooms(roomCenterList);
        floorPos.UnionWith(corridors);

        tilemapVisualizer.PaintFloorTiles(floorPos);
        Dungeon_WallGenerator.CreateWalls(floorPos, tilemapVisualizer);
    }

    private HashSet<Vector2Int> ConnectRooms(List<Vector2Int> roomCenterList) {
        HashSet<Vector2Int> corridors = new HashSet<Vector2Int>();
        var curRoomCenter = roomCenterList[Random.Range(0, roomCenterList.Count)];
        roomCenterList.Remove(curRoomCenter);

        while (roomCenterList.Count > 0) {
            Vector2Int closestCenter = FindClosestCenter(curRoomCenter, roomCenterList);
            roomCenterList.Remove(closestCenter);
            HashSet<Vector2Int> newCorridor = CreateCorridor(curRoomCenter, closestCenter);
            curRoomCenter = closestCenter;
            corridors.UnionWith(newCorridor);
        }
        return corridors;
    }

    private HashSet<Vector2Int> CreateCorridor(Vector2Int curRoomCenter, Vector2Int closestCenter) {
        HashSet<Vector2Int> corridor = new HashSet<Vector2Int>();
        var pos = curRoomCenter;
        corridor.Add(pos);
        while (pos.y != closestCenter.y) {
            if (closestCenter.y > pos.y) {
                pos += Vector2Int.up;
            }
            else if (closestCenter.y < pos.y) {
                pos += Vector2Int.down;
            }
            corridor.Add(pos);
        }
        while (pos.x != closestCenter.x) {
            if (closestCenter.x > pos.x) {
                pos += Vector2Int.right;
            }
            else if (closestCenter.x < pos.x) {
                pos += Vector2Int.left;
            }
            corridor.Add(pos);
        }
        return corridor;
    }

    private Vector2Int FindClosestCenter(Vector2Int curRoomCenter, List<Vector2Int> roomCenterList) {
        Vector2Int closest = Vector2Int.zero;
        float distance = float.MaxValue;
        foreach (var position in roomCenterList) {
            float currentDistance = Vector2.Distance(position, curRoomCenter);
            if (currentDistance < distance) {
                distance = currentDistance;
                closest = position;
            }
        }
        return closest;
    }

    private HashSet<Vector2Int> CreateSimpleRooms(List<BoundsInt> roomList) {
        HashSet<Vector2Int> floorPos = new HashSet<Vector2Int>();
        foreach (var room in roomList) {
            for (int col = offset; col < room.size.x - offset; col++) {
                for (int row = offset; row < room.size.y - offset; row++) {
                    Vector2Int pos = (Vector2Int)room.min + new Vector2Int(col, row);
                    floorPos.Add(pos);
                }
            }
        }
        return floorPos;
    }
}
