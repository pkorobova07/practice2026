using System;

namespace task10
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public class PluginLoadAttribute : Attribute
    {
        public string[] Dependencies { get; }

        public PluginLoadAttribute(params string[] dependencies)
        {
            Dependencies = dependencies ?? Array.Empty<string>();
        }
    }
}
