using UnityEngine;

public class GoalPositionSelecter : MonoBehaviour
{
    private const int MaxCount = 10;
    private const int GoalCount = 4;

    [SerializeField] private int[] _goalCounts = new int[GoalCount];


    public int GetRandomIndex()
    {
        var countMaxed = true;

        foreach(var goalCount in _goalCounts)
        {
            if (goalCount < MaxCount)
            {
                countMaxed = false;
                break;
            }
        }

        if (countMaxed)
            return -1;

        int randomIndex = -1;
        do
        {
            randomIndex = Random.Range(0, GoalCount);
        }
        while (_goalCounts[randomIndex] >= MaxCount);

        _goalCounts[randomIndex]++;

        return randomIndex;
    }
}
