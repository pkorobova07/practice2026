using System;
using System.IO;

namespace Task08
{
    public class FindFilesCommand : ICommand
    {
        private readonly string _directoryPath;
        private readonly string _searchPattern;

        public FindFilesCommand(string directoryPath, string searchPattern)
        {
            _directoryPath = directoryPath ?? throw new ArgumentNullException(nameof(directoryPath));
            _searchPattern = searchPattern ?? throw new ArgumentNullException(nameof(searchPattern));
        }

        public void Execute()
        {
            if (!Directory.Exists(_directoryPath))
            {
                Console.WriteLine($"Директория '{_directoryPath}' не существует.");
                return;
            }

            try
            {
                var files = Directory.GetFiles(_directoryPath, _searchPattern, SearchOption.AllDirectories);

                if (files.Length == 0)
                {
                    Console.WriteLine($"Файлы по маске '{_searchPattern}' не найдены.");
                }
                else
                {
                    Console.WriteLine($"Найдено {files.Length} файлов по маске '{_searchPattern}':");
                    foreach (var file in files)
                    {
                        Console.WriteLine($"  - {file}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при поиске файлов: {ex.Message}");
            }
        }
    }
}
