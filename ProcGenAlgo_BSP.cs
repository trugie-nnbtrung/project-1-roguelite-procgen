using System.Collections.Generic;
using UnityEngine;

public static class ProcGenAlgo_BSP 
{
    public static List<BoundsInt> BSP(BoundsInt spaceToSplit, int minWidth, int minHeight) {
        var roomsQueue = new Queue<BoundsInt>();
        var roomsList = new List<BoundsInt>();
        roomsQueue.Enqueue(spaceToSplit);

        while (roomsQueue.Count > 0) {
            var room = roomsQueue.Dequeue();

            // room < min size
            if (room.size.x < minWidth || room.size.y < minHeight)
                continue;

            bool canSplitH = room.size.y >= minHeight * 2;
            bool canSplitV = room.size.x >= minWidth * 2;

            // min size < room < 2 * min size, meaning it cannot be split
            if (!canSplitH && !canSplitV) {
                roomsList.Add(room);
                continue;
            }

            // if both splits are available, pick random
            // the continue above ensures at least one of the two splits are available
            bool splitH = (canSplitH && canSplitV) ? Random.value < 0.5f : canSplitH;
            if (splitH) {
                SplitHorizontally(minHeight, roomsQueue, room);
            }
            else {
                SplitVertically(minWidth, roomsQueue, room);
            }
        }
        return roomsList;
    }

    private static void SplitHorizontally(int minHeight, Queue<BoundsInt> roomsQueue, BoundsInt room) {
        var ySplit = Random.Range(minHeight, room.size.y - minHeight + 1);
        BoundsInt room1 = new BoundsInt(room.min,
            new Vector3Int(room.size.x, ySplit, room.size.z));
        BoundsInt room2 = new BoundsInt(
            new Vector3Int(room.min.x, room.min.y + ySplit, room.min.z),
            new Vector3Int(room.size.x, room.size.y - ySplit, room.size.z));
        roomsQueue.Enqueue(room1);
        roomsQueue.Enqueue(room2);
    }

    private static void SplitVertically(int minWidth, Queue<BoundsInt> roomsQueue, BoundsInt room) {
        var xSplit = Random.Range(minWidth, room.size.x - minWidth + 1);
        BoundsInt room1 = new BoundsInt(room.min,
            new Vector3Int(xSplit, room.size.y, room.size.z));
        BoundsInt room2 = new BoundsInt(
            new Vector3Int(room.min.x + xSplit, room.min.y, room.min.z),
            new Vector3Int(room.size.x - xSplit, room.size.y, room.size.z));
        roomsQueue.Enqueue(room1);
        roomsQueue.Enqueue(room2);
    }
}
