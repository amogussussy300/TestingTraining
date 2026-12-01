using System;
using System.Diagnostics;
using System.Linq;

public class Runner
{
    private readonly List<(string, string)>? Pairs = new List<(string, string)>();
    
    public Runner(List<(string, string)>? Pairs)
    {
        this.Pairs = Pairs;
    }
    
    public async Task Run(string[] args, CancellationToken cancellationToken = default)
    {
        foreach ((string, string) Pair in Pairs)
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = "dotnet",
                Arguments = $"test {Pair.Item1} --logger trx;LogFileName={Pair.Item2}{string.Join("", args)}",
                RedirectStandardError = true,
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = false,
            };

            using var process = Process.Start(startInfo);

            await process.WaitForExitAsync(cancellationToken);

            string output = await process.StandardOutput.ReadToEndAsync();
            string error = await process.StandardError.ReadToEndAsync();

            if (process.ExitCode != 0)
            {
                Environment.ExitCode = process.ExitCode;
            }

            Console.WriteLine($"Exit Code: {Environment.ExitCode}");
            Console.WriteLine($"Output:\n{output}");
            if (!string.IsNullOrEmpty(error))
            {
                Console.WriteLine($"Errors:\n{error}");
            }
        }

    }
}