using System;

namespace task10
{
    [PluginLoad("PluginA")]
    public class PluginC : IPlugin
    {
        public string Name => "PluginC";

        public void Execute()
        {
            Console.WriteLine("PluginC: Выполнение... (зависит от PluginA)");
        }
    }
}
