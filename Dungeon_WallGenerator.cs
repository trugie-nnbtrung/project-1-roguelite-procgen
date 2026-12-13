using System;
using System.Collections.Generic;
using UnityEngine;

public static class Dungeon_WallGenerator
{
    public static void CreateWalls(HashSet<Vector2Int> floorPos, TilemapVisualizer tilemapV) {
        var basicWallPos = FindWallDir(floorPos, Direction2D.dir);
        var cornerWallPos = FindWallDir(floorPos, Direction2D.diagDir);
        CreateBasicWall(tilemapV, basicWallPos, floorPos);
        CreateCornerWall(tilemapV, cornerWallPos, floorPos);
    }

    private static void CreateCornerWall(TilemapVisualizer tilemapV, HashSet<Vector2Int> cornerWallPos, HashSet<Vector2Int> floorPos) {
        foreach (var pos in cornerWallPos) {
            string neighborsBin = "";
            foreach (var dir in Direction2D.eightDir) {
                var neighborsPos = pos + dir;
                if (floorPos.Contains(neighborsPos)) {
                    neighborsBin += "1";
                }
                else
                    neighborsBin += "0";
            }
            tilemapV.PaintSingleCornerWall(pos, neighborsBin);
        }
    }

    private static void CreateBasicWall(TilemapVisualizer tilemapV, HashSet<Vector2Int> basicWallPos, HashSet<Vector2Int> floorPos) {
        foreach (var pos in basicWallPos) {
            string neighborsBin = "";
            foreach (var dir in Direction2D.dir) {
                var neighborsPos = pos + dir;
                if (floorPos.Contains(neighborsPos)) {
                    neighborsBin += "1";
                }
                else neighborsBin += "0";
            }
            tilemapV.PaintSingleWall(pos, neighborsBin);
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
