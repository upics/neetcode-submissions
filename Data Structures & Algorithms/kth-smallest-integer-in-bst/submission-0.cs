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
    public int KthSmallest(TreeNode root, int k) {
        var n = 0;
        var cur = root;
        var stack = new Stack<TreeNode>();

        while (cur != null || stack.Count > 0)
        {
            while (cur != null)
            {
                stack.Push(cur);
                cur = cur.left;
            }

            cur = stack.Pop();
            n += 1;
            if (n == k)
                return cur.val;
            
            cur = cur.right;
        }

        throw new ArgumentOutOfRangeException(nameof(k), "k is larger than the number of nodes in the BST.");

    }
}
