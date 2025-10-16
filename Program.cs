var solution = new Solution();

// Test Case 1: 7 -> 7 -> 3 -> 5, k = 2
ListNode head1 = new ListNode(7);
head1.next = new ListNode(7);
head1.next.next = new ListNode(3);
head1.next.next.next = new ListNode(5);
ListNode rotated1 = solution.RotateRight(head1, 2);
PrintList(rotated1); // Expected: 3 -> 5 -> 7 -> 7

// Test Case 2: 1 -> 2 -> 3 -> 4 -> 5, k = 3
ListNode head2 = new ListNode(1);
head2.next = new ListNode(2);
head2.next.next = new ListNode(3);
head2.next.next.next = new ListNode(4);
head2.next.next.next.next = new ListNode(5);
ListNode rotated2 = solution.RotateRight(head2, 3);
PrintList(rotated2); // Expected: 3 -> 4 -> 5 -> 1 -> 2


static void PrintList(ListNode head)
{
    ListNode? current = head;
    while (current != null)
    {
        Console.Write(current.val + " -> ");
        current = current.next;
    }
    Console.WriteLine("null");
}

public class ListNode
{
    public int val;
    public ListNode? next;
    public ListNode(int val = 0, ListNode next = null)
    {
        this.val = val;
        this.next = next;
    }
}

public class Solution
{
    public ListNode RotateRight(ListNode head, int k)
    {
        if (head == null || head.next == null || k == 0) return head;

        // Step 1: Find length and last node
        int length = 1;
        ListNode? last = head;
        while (last.next != null)
        {
            last = last.next;
            length++;
        }

        // Step 2: Form a circle
        last.next = head;

        // Step 3: Adjust k
        k = k % length;
        if (k == 0) return head; // No rotation needed
        k = length - k; // Number of nodes to move to new tail

        // Step 4: Find the new tail (k nodes from end)
        ListNode? newTail = head;
        for (int i = 1; i < k; i++)
        {
            newTail = newTail!.next;
        }

        // Step 5: Set new head and break the circle
        ListNode? newHead = newTail!.next;
        newTail.next = null;

        return newHead!;
    }
}

