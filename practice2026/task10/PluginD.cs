using System;

namespace task10
{
    [PluginLoad("PluginA", "PluginB")]
    public class PluginD : IPlugin
    {
        public string Name => "PluginD";

        public void Execute()
        {
            Console.WriteLine("PluginD: Выполнение... (зависит от PluginA и PluginB)");
        }
    }
}

