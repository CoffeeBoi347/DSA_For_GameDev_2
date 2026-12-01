using UnityEngine;

public class OddIndexSum : MonoBehaviour
{
    int[] damage = { 14, 25, 81, 65, 91, 40 };
    int sum = 0;

    private void Start()
    {
        Debug.Log(GetOddIndexSum(0, 5));
    }

    private int GetOddIndexSum(int start, int end)
    {
        if (start < 0 || end >= damage.Length || start > end)
            throw new System.ArgumentOutOfRangeException();
        for (int i = start; i <= end; i++)
        {
            if (i % 2 != 0)
            {
                sum += damage[i];
            }
        }
        return sum;
    }
}
