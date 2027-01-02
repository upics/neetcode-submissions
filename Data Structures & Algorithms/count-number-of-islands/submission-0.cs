public class Solution {
    public int NumIslands(char[][] grid) {
        int islands = 0;        

        if (grid.Length == 0)
            return islands;
        
        int rows = grid.Length;
        int cols = grid[0].Length;

        HashSet<(int, int)> visited = new();

        for (int i = 0; i < rows; i++) {
            for (int j = 0; j < cols; j++) {
                
                (int r, int c) = (i, j);

                if (grid[i][j] == '1' && !visited.Contains((r,c)))
                {
                    bfs(grid, (i,j), visited);
                    islands++;
                }
            }
        }

        return islands;
    }

    private void bfs(char[][] grid, (int i, int j) start, HashSet<(int, int)> visited)
    {
        Queue<(int, int)> points = new();
        points.Enqueue(start);
        visited.Add(start);
        while (points.Count > 0)
        {
            (int r, int c) = points.Dequeue();
            List<(int rnei,int dnei)> dir = new()
            {
                (1, 0), (-1, 0), (0, 1), (0, -1)
            };

            for (int i = 0; i < dir.Count; i++) {
                (int dr, int dc) = (r + dir[i].rnei, c + dir[i].dnei);

                if ((dr >= 0 && dr < grid.Length) && (dc >= 0 && dc < grid[dr].Length) && !visited.Contains((dr,dc)) && grid[dr][dc] == '1')
                {
                    points.Enqueue((dr,dc));
                    visited.Add((dr, dc));
                }
            }
        }
    }
}
