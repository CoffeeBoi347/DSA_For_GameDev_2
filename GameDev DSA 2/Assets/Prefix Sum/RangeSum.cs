using UnityEngine;

/// <summary>
/// Range Sum basically takes a starting index and an ending index and returns the sum of all the elements in that range from the damage array.
/// </summary>
public class RangeSum : MonoBehaviour
{
    int[] damage = { 10, 20, 35, 52, 76 };

    public int GetRangeSum(int startIndex, int endIndex)
    {
        int sum = 0;
        for (int i = startIndex; i <= endIndex; i++)
        {
            sum += damage[i];
        }

        return sum;
    }

    private void Start()
    {
        int startIndex = 1;
        int endIndex = 3;
        int rangeSum = GetRangeSum(startIndex, endIndex);
        Debug.Log($"The sum of damage from index {startIndex} to {endIndex} is: {rangeSum}");
    }
}