using UnityEngine;

/// <summary>
/// Prefix sum demo basically adds the [i-1] + [i] and stories it in a new array.
/// </summary>
public class PrefixSumDemo : MonoBehaviour
{
    int[] damage = { 10, 20, 30, 40, 50 };

    int[] GetPrefixSum(int[] ogArr)
    {
        int[] arr = new int[ogArr.Length];
        arr[0] = ogArr[0];
        
        for (int i = 1; i < ogArr.Length; i++)
        {
            arr[i] = arr[i - 1] + ogArr[i];
        }

        return arr;
    }

    private void Start()
    {
        int[] pref = GetPrefixSum(damage);
        foreach (int value in pref)
        {
            Debug.Log(value);
        }
    }
}
