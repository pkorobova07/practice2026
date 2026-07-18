using System;

namespace task10
{
    [PluginLoad]
    public class PluginA : IPlugin
    {
        public string Name => "PluginA";

        public void Execute()
        {
            Console.WriteLine("PluginA: Выполнение...");
        }
    }
}
