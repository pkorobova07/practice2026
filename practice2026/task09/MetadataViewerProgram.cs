using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Task07;

namespace task09
{
    class MetadataViewerProgram
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            if (args.Length == 0)
            {
                Console.WriteLine("Укажите путь к DLL файлу:");
                Console.WriteLine("Пример: MetadataViewer.exe \"C:\\path\\to\\library.dll\"");
                Console.WriteLine("\nИли просто перетащите DLL на exe файл.");
                return;
            }

            string dllPath = args[0];

            if (!File.Exists(dllPath))
            {
                Console.WriteLine($"Файл не найден: {dllPath}");
                return;
            }

            try
            {
                var assembly = Assembly.LoadFrom(dllPath);
                PrintAssemblyMetadata(assembly);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки сборки: {ex.Message}");
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        static void PrintAssemblyMetadata(Assembly assembly)
        {
            Console.WriteLine($"\n=== МЕТАДАННЫЕ СБОРКИ ===\n");
            Console.WriteLine($"Имя: {assembly.GetName().Name}");
            Console.WriteLine($"Версия: {assembly.GetName().Version}");
            Console.WriteLine($"Путь: {assembly.Location}");
            Console.WriteLine($"\n{new string('=', 50)}\n");

            var types = assembly.GetTypes()
                .Where(t => t.IsClass && !t.IsAbstract && !t.IsInterface)
                .OrderBy(t => t.Name)
                .ToList();

            if (types.Count == 0)
            {
                Console.WriteLine("В сборке нет публичных классов.");
                return;
            }

            Console.WriteLine($"Найдено {types.Count} классов:\n");

            foreach (var type in types)
            {
                PrintClassInfo(type);
                Console.WriteLine(new string('-', 40));
            }
        }

        static void PrintClassInfo(Type type)
        {
            Console.WriteLine($"\n📦 КЛАСС: {type.FullName}");

            var namespaceAttr = type.Namespace;
            Console.WriteLine($"  Пространство имён: {namespaceAttr ?? "(глобальное)"}");

            var displayNameAttr = type.GetCustomAttribute<DisplayNameAttribute>();
            if (displayNameAttr != null)
            {
                Console.WriteLine($"  Отображаемое имя: {displayNameAttr.DisplayName}");
            }

            var versionAttr = type.GetCustomAttribute<VersionAttribute>();
            if (versionAttr != null)
            {
                Console.WriteLine($"  Версия: {versionAttr.Major}.{versionAttr.Minor}");
            }

            var attributes = type.GetCustomAttributes();
            if (attributes.Any())
            {
                Console.WriteLine($"  Атрибуты:");
                foreach (var attr in attributes)
                {
                    Console.WriteLine($"    - {attr.GetType().Name}");
                }
            }

            var constructors = type.GetConstructors(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (constructors.Any())
            {
                Console.WriteLine($"\n   КОНСТРУКТОРЫ ({constructors.Length}):");
                foreach (var ctor in constructors)
                {
                    PrintMethodInfo(ctor);
                }
            }

            var methods = type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static)
                .Where(m => !m.IsSpecialName)
                .OrderBy(m => m.Name)
                .ToList();

            if (methods.Any())
            {
                Console.WriteLine($"\n   МЕТОДЫ ({methods.Count}):");
                foreach (var method in methods)
                {
                    PrintMethodInfo(method);
                }
            }

            var properties = type.GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static)
                .OrderBy(p => p.Name)
                .ToList();

            if (properties.Any())
            {
                Console.WriteLine($"\n   СВОЙСТВА ({properties.Count}):");
                foreach (var prop in properties)
                {
                    var displayName = prop.GetCustomAttribute<DisplayNameAttribute>();
                    Console.Write($"    - {prop.Name} ({prop.PropertyType.Name})");
                    if (displayName != null)
                    {
                        Console.Write($" [Отображаемое имя: {displayName.DisplayName}]");
                    }
                    Console.WriteLine();
                }
            }

            var fields = type.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static)
                .OrderBy(f => f.Name)
                .ToList();

            if (fields.Any())
            {
                Console.WriteLine($"\n   ПОЛЯ ({fields.Count}):");
                foreach (var field in fields)
                {
                    Console.WriteLine($"    - {field.Name} ({field.FieldType.Name})");
                }
            }
        }

        static void PrintMethodInfo(MethodBase method)
        {
            var parameters = method.GetParameters();
            var returnType = method is MethodInfo m ? m.ReturnType.Name : "void";

            Console.Write($"    {method.Name}(");

            for (int i = 0; i < parameters.Length; i++)
            {
                var p = parameters[i];
                Console.Write($"{p.ParameterType.Name} {p.Name}");
                if (i < parameters.Length - 1)
                    Console.Write(", ");
            }

            Console.WriteLine($") -> {returnType}");

            var displayNameAttr = method.GetCustomAttribute<DisplayNameAttribute>();
            if (displayNameAttr != null)
            {
                Console.WriteLine($"      Отображаемое имя: {displayNameAttr.DisplayName}");
            }

            var methodAttributes = method.GetCustomAttributes();
            if (methodAttributes.Any())
            {
                Console.WriteLine($"      Атрибуты: {string.Join(", ", methodAttributes.Select(a => a.GetType().Name))}");
            }
        }
    }
}
