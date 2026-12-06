using UnityEngine;

/// <summary>
/// even index sum. 
/// </summary>
public class EvenIndexSum : MonoBehaviour
{
    int[] damage = { 14, 25, 81, 65, 91 };
    int[] evenPrefix;

    private void Start()
    {
        BuildEvenPrefix();
        Debug.Log(GetEvenIndexSum(0, 4));
        Debug.Log(GetEvenIndexSum(1, 3)); 
    }
    private void BuildEvenPrefix()
    {
        evenPrefix = new int[damage.Length];

        evenPrefix[0] = damage[0];

        for (int i = 1; i < damage.Length; i++)
        {
            evenPrefix[i] = evenPrefix[i - 1];

            if (i % 2 == 0)
            {
                evenPrefix[i] += damage[i];
            }
        }
    }

    // dryrun: {14, 14, 95, 95, 186}

    private int GetEvenIndexSum(int start, int end)
    {
        if (start < 0 || end >= damage.Length || start > end)
            throw new System.ArgumentOutOfRangeException();

        if (start == 0)
            return evenPrefix[end];

        return evenPrefix[end] - evenPrefix[start - 1];
    }
}