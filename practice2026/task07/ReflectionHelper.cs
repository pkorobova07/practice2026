using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Task07
{
    public static class ReflectionHelper
    {
        public static string PrintTypeInfo(Type type)
        {
            if (type == null)
                return string.Empty;

            var result = new List<string>();

            var displayNameAttr = type.GetCustomAttribute<DisplayNameAttribute>();
            if (displayNameAttr != null)
            {
                result.Add($"Имя класса: {displayNameAttr.DisplayName}");
            }

            var versionAttr = type.GetCustomAttribute<VersionAttribute>();
            if (versionAttr != null)
            {
                result.Add($"Версия класса: {versionAttr.Major}.{versionAttr.Minor}");
            }

            var methods = type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static);
            foreach (var method in methods)
            {
                var methodDisplayName = method.GetCustomAttribute<DisplayNameAttribute>();
                if (methodDisplayName != null)
                {
                    result.Add($"Метод: {method.Name} -> Отображаемое имя: {methodDisplayName.DisplayName}");
                }
            }

            var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static);
            foreach (var prop in properties)
            {
                var propDisplayName = prop.GetCustomAttribute<DisplayNameAttribute>();
                if (propDisplayName != null)
                {
                    result.Add($"Свойство: {prop.Name} -> Отображаемое имя: {propDisplayName.DisplayName}");
                }
            }

            return string.Join(Environment.NewLine, result);
        }
    }
}

