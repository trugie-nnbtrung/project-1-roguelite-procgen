using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DungeonGenerator : AbstractDungeonGenerator
{
    [SerializeField]
    protected RandomWalkParamSO rwParams;

    protected override void Generate() {
        HashSet<Vector2Int> floorPos = RunRandomWalk(rwParams, startPos);
        tilemapVisualizer.Clear();
        tilemapVisualizer.PaintFloorTiles(floorPos);
        Dungeon_WallGenerator.CreateWalls(floorPos, tilemapVisualizer);
    }

    protected HashSet<Vector2Int> RunRandomWalk(RandomWalkParamSO rw_params, Vector2Int start_pos) {
        var curPos = start_pos;
        HashSet<Vector2Int> floorPos = new HashSet<Vector2Int>();
        for (int i = 0; i < rw_params.iteration; i++) {
            var path = ProcGenAlgo_RandomWalk.RandomWalk_Room(curPos, rw_params.walkLength);
            floorPos.UnionWith(path);
            if (rw_params.startRandomEachIteration) {
                curPos = floorPos.ElementAt(Random.Range(0, floorPos.Count));
            }
        }
        return floorPos;
    }
}
