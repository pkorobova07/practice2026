using System;
using System.Collections.Generic;

namespace Task08
{
    public static class CommandRunner
    {
        public static void RunCommands(List<ICommand> commands)
        {
            if (commands == null || commands.Count == 0)
            {
                Console.WriteLine("Нет команд для выполнения.");
                return;
            }

            Console.WriteLine($"\nВыполнение {commands.Count} команд:");

            foreach (var command in commands)
            {
                Console.WriteLine($"\n--- {command.GetType().Name} ---");
                command.Execute();
            }
        }

        public static void RunCommandsFromDll(string dllPath)
        {
            var commands = CommandLoader.LoadCommands(dllPath);
            RunCommands(commands);
        }
    }
}

