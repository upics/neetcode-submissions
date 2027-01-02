public class Solution {
    public int MaxAreaOfIsland(int[][] grid) {
        int area = 0;
        if (grid.Length == area)
            return area;
        
        int rows = grid.Length;
        int cols = grid[0].Length;
        HashSet<(int, int)> visit = new();


        int Dfs(int r, int c)
        {

            if (r < 0 || r == rows || c < 0 || c == cols || grid[r][c] == 0 || visit.Contains((r,c)))
                return 0;
            
            visit.Add((r,c));

            return 1 + Dfs(r + 1, c) + Dfs (r - 1, c) + Dfs(r, c + 1) + Dfs(r, c - 1);
        }

        for (int i = 0; i < rows; i++) {
            for (int j = 0; j < cols; j++) {
                area = Math.Max(area, Dfs(i,j));
            }
            
        }

        return area;
    }
}
