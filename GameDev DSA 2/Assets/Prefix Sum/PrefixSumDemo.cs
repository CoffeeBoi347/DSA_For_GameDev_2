using UnityEngine;

/// <summary>
/// Prefix sum demo basically adds the [i-1] + [i] and stories it in a new array.
/// </summary>
public class PrefixSumDemo : MonoBehaviour
{
    public static int[] BuildPrefixSumStandard(int[] arr)
    {
        int n = arr.Length;
        int[] prefixSum = new int[n];
        prefixSum[0] = arr[0];

        for (int i = 1; i < n; i++)
        {
            prefixSum[i] = prefixSum[i - 1] + arr[i];
        }

        return prefixSum;
    }

    public static int[] BuildInPlacePrefixSum(int[] arr)
    {
        int n = arr.Length;
        for (int i = 1; i < n; i++)
        {
            arr[i] += arr[i - 1];
        }
        return arr;
    }

    public static int GetRangeSum(int[] prefix, int left, int right)
    {
        if (left == 0) return prefix[right];
        return prefix[right] - prefix[left - 1];
    }
}
