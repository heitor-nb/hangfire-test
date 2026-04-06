using System;
using System.IO;

namespace HangfireTest;

public class TestJob
{
    private static readonly string OutputDirectory = Path.Combine(AppContext.BaseDirectory, "output");
    private static readonly string OutputFilePath = Path.Combine(OutputDirectory, "horarios.txt");

    public void Execute()
    {
        var currentUtcTime = DateTime.UtcNow;

        Directory.CreateDirectory(OutputDirectory);
        File.AppendAllText(OutputFilePath, $"{currentUtcTime:O}{Environment.NewLine}");
    }
}
