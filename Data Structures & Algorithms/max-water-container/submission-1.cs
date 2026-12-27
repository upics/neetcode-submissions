public class Solution {
    public int MaxArea(int[] heights) {
        int height = 0;
        int width = 0;


        int l = 0;
        int r = heights.Length - 1;
        int area = 0;
        while (l<r)
        {
            if (heights[l] <= heights[r])
            {
                area = Math.Max(area, heights[l] * (r - l));
                l++;
            }
            else if (heights[l] > heights[r])
            {
                area = Math.Max(area, heights[r] * (r - l));
                r--;
            }
        }

        return area;
    }
}
