using System;
using System.Diagnostics;
using System.Threading;

class HeavyObject
{
    public int Id;
    public static int FinalizedCount = 0;
    public static int FirstId = -1;
    public HeavyObject(int id)
    {
        Id = id;
    }
    ~HeavyObject()
    {
        int count = Interlocked.Increment(ref FinalizedCount);
        if (FirstId == -1)
        {
            FirstId = Id;
        }
    }
}
class Program
{
    static void Main()
    {
        int N = 2000000;
        Stopwatch sw = Stopwatch.StartNew();
        for (int i = 0; i < N; i++)
        {
            new HeavyObject(i);
        }
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        sw.Stop();
        Console.WriteLine($"Всего: {HeavyObject.FinalizedCount}");
        Console.WriteLine($"Первый объект попавший под GC: {HeavyObject.FirstId}");
        Console.WriteLine($"Время: {sw.ElapsedMilliseconds} ms");
    }
}