public class Solution {
    public bool SearchMatrix(int[][] matrix, int target) {
        
        int l = 0;
        int r = matrix.Length - 1;
        int mid = 0;
        while (l <= r)
        {
            mid = l + (r - l) / 2;
            if (!(matrix != null && mid >= 0 && mid < matrix.Length))
            {
                mid = mid + 1;
            }

            if (matrix[mid][0] < target && matrix[mid][matrix[mid].Length - 1] >= target)
            {
                int t = 0;
                int b = matrix[mid].Length - 1;
                int internalMid = 0;
                while (t <= b)
                {
                    internalMid = t + (b - t) / 2;

                    if (matrix[mid][internalMid] < target)
                    {
                        t = internalMid + 1;
                    }
                    else if (matrix[mid][internalMid] > target)
                    {
                        b = internalMid - 1;
                    }
                    else
                    {
                        return true;
                    }
                }
                return false;
            }
            else if (matrix[mid][0] > target)
            {
                r = mid - 1;
            }
            else if (matrix[mid][0] < target)
            {
                l = mid + 1;
            }
            else
            {
                return true;
            }
        }

        return false;
    }
}
