using System;

namespace task10
{
    [PluginLoad]
    public class PluginB : IPlugin
    {
        public string Name => "PluginB";

        public void Execute()
        {
            Console.WriteLine("PluginB: Выполнение...");
        }
    }
}
