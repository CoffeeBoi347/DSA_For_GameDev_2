
using UnityEngine;

/// <summary>
/// Mix of prefix sum and range sum query.
/// </summary>
public class DamageAnalyzer : MonoBehaviour
{
    int[] damage = { 10, 20, 30, 40, 50 };
    int[] prefixSum;

    private void Start()
    {
        BuildPrefixSum();

        Debug.Log(GetSumRange(1, 4)); // 140
        Debug.Log(GetSumRange(0, 2)); // 60
    }

    private void BuildPrefixSum()
    {
        prefixSum = new int[damage.Length];

        prefixSum[0] = damage[0];

        for (int i = 1; i < damage.Length; i++)
        {
            prefixSum[i] = prefixSum[i - 1] + damage[i];
        }
    }

    private int GetSumRange(int start, int end)
    {
        if (start < 0 || end >= prefixSum.Length || start > end)
            throw new System.ArgumentOutOfRangeException();

        if (start == 0)
            return prefixSum[end];

        return prefixSum[end] - prefixSum[start - 1];
    }
}
