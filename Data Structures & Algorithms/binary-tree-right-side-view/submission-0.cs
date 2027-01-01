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
    public List<int> RightSideView(TreeNode root) {
        
        var res = new List<int>();
        var q = new Queue<TreeNode>();
        q.Enqueue(root);

        while (q.Count > 0)
        {
            int qLen = q.Count;
            TreeNode rightNode = null;
            for (int i = 0; i < qLen; i++) {
                var node = q.Dequeue();
                
                if (node is not null)
                {
                    rightNode = node;
                    q.Enqueue(node.left);
                    q.Enqueue(node.right);
                }

            }
            if (rightNode != null)
                res.Add(rightNode.val);
        }


        return res;


    }
}
