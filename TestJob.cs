using System;

namespace HangfireTest;

public class TestJob
{
    public void Execute() => Console.WriteLine(DateTime.UtcNow);
}
