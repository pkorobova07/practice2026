using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace Task08
{
    public static class CommandLoader
    {
        public static List<ICommand> LoadCommands(string dllPath)
        {
            var commands = new List<ICommand>();

            if (!File.Exists(dllPath))
            {
                Console.WriteLine($"Библиотека не найдена: {dllPath}");
                return commands;
            }

            try
            {
                var assembly = Assembly.LoadFrom(dllPath);
                var commandTypes = assembly.GetTypes()
                    .Where(t => typeof(ICommand).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract)
                    .ToList();

                foreach (var type in commandTypes)
                {
                    try
                    {
                        var instance = Activator.CreateInstance(type);
                        if (instance is ICommand command)
                        {
                            commands.Add(command);
                        }
                    }
                    catch
                    {
                        Console.WriteLine($"Не удалось создать экземпляр {type.Name}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки сборки: {ex.Message}");
            }

            return commands;
        }
    }
}

