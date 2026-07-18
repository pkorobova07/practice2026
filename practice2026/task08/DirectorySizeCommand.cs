using System;
using System.IO;
using System.Linq;

namespace Task08
{
    public class DirectorySizeCommand : ICommand
    {
        private readonly string _directoryPath;

        public DirectorySizeCommand(string directoryPath)
        {
            _directoryPath = directoryPath ?? throw new ArgumentNullException(nameof(directoryPath));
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
                long size = GetDirectorySize(_directoryPath);
                Console.WriteLine($"Размер директории '{_directoryPath}': {FormatSize(size)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при вычислении размера: {ex.Message}");
            }
        }

        private long GetDirectorySize(string path)
        {
            return Directory.GetFiles(path, "*", SearchOption.AllDirectories)
                           .Sum(file => new FileInfo(file).Length);
        }

        private string FormatSize(long bytes)
        {
            string[] suffixes = { "Б", "КБ", "МБ", "ГБ", "ТБ" };
            int counter = 0;
            decimal number = bytes;

            while (Math.Round(number / 1024) >= 1)
            {
                number /= 1024;
                counter++;
            }

            return $"{number:n1} {suffixes[counter]}";
        }
    }
}
