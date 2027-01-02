public class Solution {
    public int OrangesRotting(int[][] grid) {
        if (grid.Length == 0)
            return -1;
        
        int rows = grid.Length;
        int cols = grid[0].Length;

        int fresh = 0;
        int time = 0;

        Queue<(int,int)> rotten = new();
        for (int i = 0; i < rows; i++) {
            for (int j = 0; j < cols; j++) {
                if (grid[i][j] == 1)
                    fresh++;
                if (grid[i][j] == 2)
                    rotten.Enqueue((i,j));
            }
        }

        (int dr, int dc)[] dirs = [(1,0), (0,1), (0,-1), (-1,0)];
        while (rotten.Count > 0 && fresh > 0)
        {
            int qLen = rotten.Count;
            for (int i = 0; i < qLen; i++) {
                (int r, int c) = rotten.Dequeue();
                for (int j = 0; j < dirs.Length; j++) {
                    int newR = r + dirs[j].dr;
                    int newC = c + dirs[j].dc;
                    
                    if(newR < 0 || newR == rows || newC < 0 || newC == cols || grid[newR][newC] != 1 )
                        continue;
                    else
                    {
                        rotten.Enqueue((newR,newC));
                        grid[newR][newC] = 2;
                        fresh--;
                    }
                }    
            }
            time++;
        }

        return fresh == 0 ? time : -1;
    }
}
