using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace DelegatesAndEvents
{
    
    // 1 Метод GetMax
    
    public static class CollectionExtensions
    {
        public static T GetMax<T>(this IEnumerable<T> collection, Func<T, float> convertToNumber)
            where T : class
        {
            if (collection == null)
                throw new ArgumentNullException(nameof(collection));
            if (convertToNumber == null)
                throw new ArgumentNullException(nameof(convertToNumber));

            T maxItem = null;
            float maxValue = float.MinValue;
            bool hasItems = false;

            foreach (var item in collection)
            {
                if (item == null) continue;

                float value = convertToNumber(item);
                if (!hasItems || value > maxValue)
                {
                    maxValue = value;
                    maxItem = item;
                    hasItems = true;
                }
            }

            return maxItem;
        }
    }

   
    // 2-4 События +args + cancellation
    
    public class FileArgs : EventArgs
    {
        public string FileName { get; }
        public bool Cancel { get; set; }  

        public FileArgs(string fileName)
        {
            FileName = fileName;
        }
    }

    public class FileSearcher
    {
      
        public event EventHandler<FileArgs> FileFound;

        public void Search(string directoryPath, bool recursive = false)
        {
            if (!Directory.Exists(directoryPath))
            {
                Console.WriteLine($"Каталог не найден: {directoryPath}");
                return;
            }

            SearchInternal(directoryPath, recursive);
        }

        private void SearchInternal(string directoryPath, bool recursive)
        {
            try
            {
                
                foreach (string file in Directory.GetFiles(directoryPath))
                {
                    var args = new FileArgs(file);
                    OnFileFound(args);

                    
                    if (args.Cancel)
                    {
                        Console.WriteLine(">>> Поиск отменён из обработчика события");
                        return;
                    }
                }

                
                if (recursive)
                {
                    foreach (string dir in Directory.GetDirectories(directoryPath))
                    {
                        SearchInternal(dir, recursive);
                    }
                }
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine($"Нет доступа к папке: {directoryPath}");
            }
        }

        protected virtual void OnFileFound(FileArgs e)
        {
            FileFound?.Invoke(this, e);
        }
    }

    
    // 5. workwork
    
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Демонстрация делегатов и событий ===\n");

            //  1 max
            Console.WriteLine("--- Поиск максимального элемента ---");

            var people = new List<Person>
            {
                new Person("Анна", 25),
                new Person("Борис", 42),
                new Person("Виктор", 31),
                new Person("Галина", 19)
            };

            
            Person oldest = people.GetMax(p => p.Age);

            Console.WriteLine($"Самый старший: {oldest?.Name}, возраст {oldest?.Age}");
            Console.WriteLine();

            
            Console.WriteLine("--- Обход каталога с событиями ---");

            var searcher = new FileSearcher();

            // wow
            searcher.FileFound += (sender, e) =>
            {
                Console.WriteLine($"Найден файл: {e.FileName}");

                // vremenno primer
                if (e.FileName.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine(">>> Обнаружен .txt файл — отменяем дальнейший поиск");
                    e.Cancel = true;
                }
            };

            // v etoi papke
            string path = Directory.GetCurrentDirectory();
            Console.WriteLine($"Ищем файлы в: {path}\n");

            searcher.Search(path, recursive: false);

            Console.WriteLine("\nГотово.");
        }
    }

    // help
    public class Person
    {
        public string Name { get; }
        public int Age { get; }

        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }
    }
}