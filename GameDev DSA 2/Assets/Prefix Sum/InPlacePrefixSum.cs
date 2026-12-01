using UnityEngine;

public class InPlacePrefixSum : MonoBehaviour
{
    int[] arr = { 14, 25, 81, 65, 91 };

    private void Start()
    {
        BuildInPlacePrefixSum();

        foreach (var item in arr)
        {
            Debug.Log(item);
        }
    }

    private void BuildInPlacePrefixSum()
    {
        for (int i = 1; i < arr.Length; i++)
        {
            arr[i] += arr[i - 1];
        }
    }
}
