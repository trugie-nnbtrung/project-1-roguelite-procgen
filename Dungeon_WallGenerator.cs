using System;
using System.Collections.Generic;
using UnityEngine;

public static class Dungeon_WallGenerator
{
    public static void CreateWalls(HashSet<Vector2Int> floorPos, TilemapVisualizer tilemapV) {
        var basicWallPos = FindWallDir(floorPos, Direction2D.dir);

        foreach (var pos in basicWallPos) {
            tilemapV.PaintSingleWall(pos);
        }

    }

    private static HashSet<Vector2Int> FindWallDir(HashSet<Vector2Int> floorPos, List<Vector2Int> dirList) {
        HashSet<Vector2Int> wallPos = new HashSet<Vector2Int>();
        foreach (var pos in floorPos) {
            foreach (var dir in dirList) {
                var neighborPos = pos + dir;
                if (!floorPos.Contains(neighborPos)) {
                    wallPos.Add(neighborPos);
                }
            }
        }

        return wallPos;
    }
}
