public class ParityPrefixSum
{
    private int[] oddPrefixSum;
    private int[] evenPrefixSum;

    public ParityPrefixSum(int[] arr)
    {
        int n = arr.Length;
        oddPrefixSum = new int[n];
        evenPrefixSum = new int[n];

        oddPrefixSum[0] = arr[0];
        evenPrefixSum[0] = 0; // The first element of the even prefix sum is 0 since there are no even indexed elements before index 0.

        for (int i = 1; i < n; i++)
        {
            oddPrefixSum[i] = evenPrefixSum[i - 1] + (i % 2 == 1 ? arr[i] : 0);
            evenPrefixSum[i] = oddPrefixSum[i - 1] + (i % 2 == 0 ? arr[i] : 0);
        }
    }

    public int GetOddPrefixSum(int left, int right)
    {
        if (left == 0) return oddPrefixSum[right];

        int lSum = (left > 0) ? oddPrefixSum[left - 1] : 0;
        return oddPrefixSum[right] - lSum;
    }

    public int GetEvenPrefixSum(int left, int right)
    {
        if (left == 0) return evenPrefixSum[right];

        int lSum = (left > 0) ? evenPrefixSum[left - 1] : 0;
        return evenPrefixSum[right] - lSum;
    }
}