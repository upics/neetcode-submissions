public class Solution {
    public int MinEatingSpeed(int[] piles, int h) {
        int l = 1;
        int r = piles.Max(x => x);
        int minimum = r;
        while (l <= r)
        {
            long total = 0;
            int mid = (l + r) / 2;
            
            for (int i = 0; i < piles.Length; i++) {
                total += (long)Math.Ceiling((double)piles[i] / mid);
            }

            if (total <= h)
            {
                minimum = Math.Min(minimum, mid);
                r = mid - 1;
            }
            else
                l = mid + 1;
        }   
        return minimum;

    }
}
