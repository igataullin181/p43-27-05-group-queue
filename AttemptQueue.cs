static class AttemptQueue
{
    // Условие: README.md, пункт 1.
    public static List<int> DefenseOrder(List<int> teams, List<int> failFirst)
    {
        var queue = new Queue<int>(teams);
        var fail = new HashSet<int>(failFirst);
        var order = new List<int>();

        while (queue.Count > 0)
        {
            int team = queue.Dequeue();
            order.Add(team);
            if (fail.Contains(team))
            {
                fail.Remove(team);
                queue.Enqueue(team);
            }
        }
        return order;
    }
}
