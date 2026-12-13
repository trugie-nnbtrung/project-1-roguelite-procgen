using UnityEngine;

[CreateAssetMenu(fileName = "RandomWalkParam_", menuName = "ProcGenSO/RandomWalkParamSO")]
public class RandomWalkParamSO : ScriptableObject
{
    public int iteration = 10;
    public int walkLength = 10;
    public bool startRandomEachIteration = true;
}
