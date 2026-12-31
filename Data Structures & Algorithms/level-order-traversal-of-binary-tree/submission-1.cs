/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */
 
public class Solution {
    public List<List<int>> LevelOrder(TreeNode root) {
        List<List<int>> res = new ();

        Queue<TreeNode> col = new();
        col.Enqueue(root);

        while (col.Count > 0)
        {
            int qLen = col.Count;
            List<int> list = new();

            for (int i = 0; i < qLen; i++) {
                TreeNode node = col.Dequeue();
                if (node is not null)
                {
                    list.Add(node.val);
                    col.Enqueue(node.left);
                    col.Enqueue(node.right);
                }
            }

            if (list.Count > 0)
                res.Add(list);
        }
        
        return res;
        
    }
}
