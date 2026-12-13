using System.Collections.Generic;
using UnityEngine;

public static class ProcGenAlgo_RandomWalk
{
    // Hashset because random walk doesn't process the same tile twice
    public static HashSet<Vector2Int> RandomWalk_Room(Vector2Int startPos, int walkLength) {
        HashSet<Vector2Int> path = new HashSet<Vector2Int>();
        path.Add(startPos);
        var prevPos = startPos;

        for (int i = 0; i < walkLength; i++) {
            var nextPos = prevPos + Direction2D.dir[Random.Range(0, Direction2D.dir.Count)];
            path.Add(nextPos);
            prevPos = nextPos;
        }
        return path;
    }

    public static List<Vector2Int> RandomWalk_Corridor(Vector2Int startPos, int corLength) {
        List<Vector2Int> corridor = new List<Vector2Int>();
        var dir = Direction2D.dir[Random.Range(0, Direction2D.dir.Count)]; // Caches here because it's not random
        var curPos = startPos;

        for (int i = 0; i < corLength; i++) {
            curPos += dir;
            corridor.Add(curPos);
        }
        return corridor;
    }
}

public static class Direction2D {
    public static List<Vector2Int> dir = new List<Vector2Int> {
        Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left
    };

    public static List<Vector2Int> diagDir = new List<Vector2Int> {
        new Vector2Int(1,1), // Upright
        new Vector2Int(1,-1), // Downright
        new Vector2Int(-1,-1), // Downleft
        new Vector2Int(-1,1), // Upleft
    };

    public static List<Vector2Int> eightDir = new List<Vector2Int> {
        Vector2Int.up,
        new Vector2Int(1,1), // Upright
        Vector2Int.right,
        new Vector2Int(1,-1), // Downright
        Vector2Int.down,
        new Vector2Int(-1,-1), // Downleft
        Vector2Int.left,
        new Vector2Int(-1,1), // Upleft
    };
}
