using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace task10
{
    public static class PluginManager
    {
        public static List<IPlugin> LoadAndExecutePlugins(string directoryPath)
        {
            var plugins = new List<IPlugin>();
            var dllFiles = Directory.GetFiles(directoryPath, "*.dll", SearchOption.AllDirectories);

            var allTypes = new List<Type>();

            foreach (var dll in dllFiles)
            {
                try
                {
                    var assembly = Assembly.LoadFrom(dll);
                    var types = assembly.GetTypes()
                        .Where(t => typeof(IPlugin).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract)
                        .ToList();
                    allTypes.AddRange(types);
                }
                catch { }
            }

            var pluginTypes = allTypes
                .Where(t => t.GetCustomAttribute<PluginLoadAttribute>() != null)
                .ToList();

            var executed = new HashSet<string>();
            var result = new List<IPlugin>();

            foreach (var type in pluginTypes)
            {
                LoadPlugin(type, pluginTypes, executed, result);
            }

            foreach (var plugin in result)
            {
                Console.WriteLine($"\nВыполнение: {plugin.Name}");
                plugin.Execute();
            }

            return result;
        }

        private static void LoadPlugin(Type type, List<Type> allTypes, HashSet<string> executed, List<IPlugin> result)
        {
            var attr = type.GetCustomAttribute<PluginLoadAttribute>();
            var pluginName = type.Name;

            if (executed.Contains(pluginName))
                return;

            if (attr != null && attr.Dependencies != null)
            {
                foreach (var dep in attr.Dependencies)
                {
                    var depType = allTypes.FirstOrDefault(t => t.Name == dep);
                    if (depType != null)
                    {
                        LoadPlugin(depType, allTypes, executed, result);
                    }
                }
            }

            try
            {
                var instance = Activator.CreateInstance(type) as IPlugin;
                if (instance != null)
                {
                    executed.Add(pluginName);
                    result.Add(instance);
                    Console.WriteLine($"Загружен плагин: {pluginName}");
                }
            }
            catch { }
        }
    }
}
