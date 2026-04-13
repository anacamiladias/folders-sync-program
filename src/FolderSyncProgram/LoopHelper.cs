using System;
using System.Threading;

public class LoopHelper
{
    public static void LoopRun(int seconds, Action action)
    {
        while (true)
        {
            action();
            Thread.Sleep(seconds*1000);
        }
    }
}