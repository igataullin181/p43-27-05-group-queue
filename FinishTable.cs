static class FinishTable
{
    // Условие: README.md, пункт 2.
    public static Dictionary<int, int> FinishTimes(List<int> attempts, int length)
    {
        var finish = new Dictionary<int, int>();
        int time = 0;
        foreach (int team in attempts)
        {
            time += length;
            finish[team] = time;
        }
        return finish;
    }
}
