using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace AsyncAwait.Examples;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("=== Async and Await Examples ===\n");

        await DemonstrateBasicAsync();
        await DemonstrateMultipleAsync();
        await DemonstrateTaskWhenAll();
        await DemonstrateCancellation();
    }

    static async Task DemonstrateBasicAsync()
    {
        Console.WriteLine("1. Basic Async/Await:");

        Console.WriteLine("  Starting async operation...");
        string result = await SimulateAsyncOperation("Data");
        Console.WriteLine($"  Result: {result}\n");
    }

    static async Task<string> SimulateAsyncOperation(string input)
    {
        // Simulate async work (e.g., API call, file I/O)
        await Task.Delay(1000);
        return $"{input} processed";
    }

    static async Task DemonstrateMultipleAsync()
    {
        Console.WriteLine("2. Multiple Async Operations:");

        var task1 = SimulateAsyncOperation("Task 1");
        var task2 = SimulateAsyncOperation("Task 2");
        var task3 = SimulateAsyncOperation("Task 3");

        // Wait for all tasks
        await Task.WhenAll(task1, task2, task3);

        Console.WriteLine($"  Task 1: {task1.Result}");
        Console.WriteLine($"  Task 2: {task2.Result}");
        Console.WriteLine($"  Task 3: {task3.Result}\n");
    }

    static async Task DemonstrateTaskWhenAll()
    {
        Console.WriteLine("3. Task.WhenAll:");

        var tasks = new List<Task<string>>
        {
            SimulateAsyncOperation("A"),
            SimulateAsyncOperation("B"),
            SimulateAsyncOperation("C")
        };

        string[] results = await Task.WhenAll(tasks);
        Console.WriteLine($"  Results: {string.Join(", ", results)}\n");
    }

    static async Task DemonstrateCancellation()
    {
        Console.WriteLine("4. Cancellation Token:");

        using CancellationTokenSource cts = new CancellationTokenSource();
        
        // Cancel after 2 seconds
        cts.CancelAfter(2000);

        try
        {
            await LongRunningOperation(cts.Token);
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("  Operation was cancelled\n");
        }
    }

    static async Task LongRunningOperation(CancellationToken cancellationToken)
    {
        for (int i = 0; i < 10; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Console.WriteLine($"  Working... {i + 1}/10");
            await Task.Delay(500, cancellationToken);
        }
    }
}
