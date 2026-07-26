using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {

        
        string[] threeFiles = new[]
        {
            "file1.txt",
            "file2.txt",
            "file3.txt"
        };

        
        CreateTestFiles(threeFiles);

        Console.WriteLine(" Подсчёт пробелов в 3 файлах параллельно:");
        int totalSpaces3 = await CountSpacesInThreeFilesAsync(threeFiles);
        Console.WriteLine($"   Общее количество пробелов в 3 файлах: {totalSpaces3}\n");

        
        Console.WriteLine(" Подсчёт пробелов во всех файлах текущей папки:");

        var sw = new Stopwatch();
        sw.Start();

        int totalSpacesAll = await CountSpacesInDirectoryAsync(Directory.GetCurrentDirectory());

        sw.Stop();

        Console.WriteLine($"   Общее количество пробелов во всех файлах: {totalSpacesAll}");
        Console.WriteLine($"   Время выполнения: {sw.ElapsedMilliseconds} мс");
    }

   // v 1 files
    static async Task<int> CountSpacesInFileAsync(string filePath)
    {
        
        string content = await File.ReadAllTextAsync(filePath);

        
        int spaces = content.Count(c => c == ' ');

        Console.WriteLine($"   Файл: {Path.GetFileName(filePath)} → пробелов: {spaces}");
        return spaces;
    }

    // vo vseh files
    static async Task<int> CountSpacesInThreeFilesAsync(string[] files)
    {
        
        Task<int>[] tasks = files
            .Select(file => CountSpacesInFileAsync(file))
            .ToArray();

       
        int[] results = await Task.WhenAll(tasks);

       
        return results.Sum();
    }

    //all in one async
    static async Task<int> CountSpacesInDirectoryAsync(string directoryPath)
    {
        
        string[] files = Directory.GetFiles(directoryPath);

        
        Task<int>[] tasks = files
            .Select(file => CountSpacesInFileAsync(file))
            .ToArray();

        // Ждём все
        int[] results = await Task.WhenAll(tasks);

        return results.Sum();
    }

   
    static void CreateTestFiles(string[] fileNames)
    {
        string[] contents = new[]
        {
            "Hello world this is a test file with some spaces",
            "Another file  with  more   spaces here",
            "Third file without many spaces"
        };

        for (int i = 0; i < fileNames.Length; i++)
        {
            if (!File.Exists(fileNames[i]))
            {
                File.WriteAllText(fileNames[i], contents[i]);
            }
        }
    }
}