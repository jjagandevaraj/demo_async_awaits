using System;
using System.IO;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("Reading files asynchronously...\n");

        try
        {
            // Start all file reads in parallel
            var file1Task = ReadFileAsync(@"C:\Users\Jagan\source\repos\demo_async_awaits\demo_async_awaits\movies.txt");
            var file2Task = ReadFileAsync(@"C:\Users\Jagan\source\repos\demo_async_awaits\demo_async_awaits\songs.txt");
            var file3Task = ReadFileAsync(@"C:\Users\Jagan\source\repos\demo_async_awaits\demo_async_awaits\books.txt");

            // Await all tasks together
            var results = await Task.WhenAll(file1Task, file2Task, file3Task);

            Console.WriteLine("=== File Contents ===\n");

            Console.WriteLine("File 1:");
            Console.WriteLine(results[0]);
            Console.WriteLine();

            Console.WriteLine("File 2:");
            Console.WriteLine(results[1]);
            Console.WriteLine();

            Console.WriteLine("File 3:");
            Console.WriteLine(results[2]);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        Console.WriteLine("\nDone.");
    }

    static async Task<string> ReadFileAsync(string path)
    {
        Console.WriteLine($"Starting read: {path}");

        // Asynchronous file read
        using var reader = new StreamReader(path);
        string content = await reader.ReadToEndAsync();

        Console.WriteLine($"Finished read: {path}");
        return content;
    }
}