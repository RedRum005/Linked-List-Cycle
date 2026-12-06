Random random = new Random();

ListNode head = new ListNode(random.Next(1, 100));
ListNode current = head;

List<ListNode> nodes = new List<ListNode> { head };

for (int i = 1; i < 10; i++)
{
    current.next = new ListNode(random.Next(1, 100));
    current = current.next;
    nodes.Add(current);
}

bool createCycle = random.Next(0, 2) == 1;

if (createCycle)
{
    int cycleIndex = random.Next(0, nodes.Count);
    current.next = nodes[cycleIndex];

    Console.WriteLine($"Создан цикл на элемент с индексом {cycleIndex}");
}
else
{
    Console.WriteLine("Список без цикла");
}

Solution solution = new Solution();
bool result = solution.HasCycle(head);

Console.WriteLine($"HasCycle: {result}");



public class ListNode
{
    public int val;
    public ListNode next;
    public ListNode(int x)
    {
        val = x;
        next = null;
    }
}




public class Solution
{
    public bool HasCycle(ListNode head)
    {
        var visited = new HashSet<ListNode>();

        while (head != null)
        {
            if (!visited.Add(head))
                return true;

            head = head.next;
        }

        return false;

    }
}

