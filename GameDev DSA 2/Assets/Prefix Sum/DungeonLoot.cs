using System.Collections.Generic;
using UnityEngine;

public class DungeonLoot : MonoBehaviour
{
    private void Start()
    {
        int[] sums = { 3, 8, 1, 5, 7, 9 };
        int[,] queries = new int[,] { { 0, 2 }, { 1, 3 }, { 0, 4 } };
        List<long> results = ReturnPrefixSum(sums, queries);
        
        Debug.Log($"Results: {string.Join(", ", results)}");
    }

    public static List<long> ReturnPrefixSum(int[] a, int[,] b)
    {
        int n = a.Length;
        long[] prefixSum = new long[n];

        prefixSum[0] = a[0]; // set first element of prefix sum array to first element of input array

        for (int i = 1; i < n; i++)
        {
            prefixSum[i] = prefixSum[i - 1] + a[i]; // calculate prefix sum for each element 
        }

        List<long> result = new List<long>();
        int m = b.GetLength(0); // get number of queries

        for (int i = 0; i < m; i++)
        {
            int left = b[i, 0];
            int right = b[i, 1];
            long sum = 0;

            if (left == 0)
            {
                sum = prefixSum[right]; // if left index is 0, return prefix sum at right index
            }
            else
            {
                sum = prefixSum[right] - prefixSum[left - 1]; // otherwise, return difference of prefix sums
            }

            result.Add(sum); // add result to list
        }

        return result; // return list of results
    }
}
