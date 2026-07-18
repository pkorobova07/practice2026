using System;
using System.Reflection;
using Task07;
using Xunit;

namespace task07tests
{
    public class AttributeReflectionTests
    {
        [Fact]
        public void Class_HasDisplayNameAttribute()
        {
            var type = typeof(SampleClass);
            var attribute = type.GetCustomAttribute<DisplayNameAttribute>();
            Assert.NotNull(attribute);
            Assert.Equal("Пример класса", attribute.DisplayName);
        }

        [Fact]
        public void Method_HasDisplayNameAttribute()
        {
            var method = typeof(SampleClass).GetMethod("TestMethod");
            var attribute = method.GetCustomAttribute<DisplayNameAttribute>();
            Assert.NotNull(attribute);
            Assert.Equal("Тестовый метод", attribute.DisplayName);
        }

        [Fact]
        public void Property_HasDisplayNameAttribute()
        {
            var prop = typeof(SampleClass).GetProperty("Number");
            var attribute = prop.GetCustomAttribute<DisplayNameAttribute>();
            Assert.NotNull(attribute);
            Assert.Equal("Числовое свойство", attribute.DisplayName);
        }

        [Fact]
        public void Class_HasVersionAttribute()
        {
            var type = typeof(SampleClass);
            var attribute = type.GetCustomAttribute<VersionAttribute>();
            Assert.NotNull(attribute);
            Assert.Equal(1, attribute.Major);
            Assert.Equal(0, attribute.Minor);
        }

        [Fact]
        public void ReflectionHelper_PrintTypeInfo_ContainsClassName()
        {
            var result = ReflectionHelper.PrintTypeInfo(typeof(SampleClass));
            Assert.Contains("Имя класса: Пример класса", result);
        }

        [Fact]
        public void ReflectionHelper_PrintTypeInfo_ContainsVersion()
        {
            var result = ReflectionHelper.PrintTypeInfo(typeof(SampleClass));
            Assert.Contains("Версия класса: 1.0", result);
        }

        [Fact]
        public void ReflectionHelper_PrintTypeInfo_ContainsMethodDisplayName()
        {
            var result = ReflectionHelper.PrintTypeInfo(typeof(SampleClass));
            Assert.Contains("Метод: TestMethod -> Отображаемое имя: Тестовый метод", result);
        }

        [Fact]
        public void ReflectionHelper_PrintTypeInfo_ContainsPropertyDisplayName()
        {
            var result = ReflectionHelper.PrintTypeInfo(typeof(SampleClass));
            Assert.Contains("Свойство: Number -> Отображаемое имя: Числовое свойство", result);
        }

        [Fact]
        public void ReflectionHelper_PrintTypeInfo_DoesNotContainMethodWithoutAttribute()
        {
            var result = ReflectionHelper.PrintTypeInfo(typeof(SampleClass));
            Assert.DoesNotContain("AnotherMethod", result);
        }

        [Fact]
        public void ReflectionHelper_PrintTypeInfo_ReturnsEmpty_WhenTypeIsNull()
        {
            var result = ReflectionHelper.PrintTypeInfo(null);
            Assert.Empty(result);
        }

        [Fact]
        public void DisplayNameAttribute_InheritsFromAttribute()
        {
            var attribute = new DisplayNameAttribute("Test");
            Assert.IsAssignableFrom<Attribute>(attribute);
        }

        [Fact]
        public void VersionAttribute_InheritsFromAttribute()
        {
            var attribute = new VersionAttribute(2, 3);
            Assert.IsAssignableFrom<Attribute>(attribute);
        }

        [Fact]
        public void SampleClass_HasBothAttributes()
        {
            var type = typeof(SampleClass);
            var displayNameAttr = type.GetCustomAttribute<DisplayNameAttribute>();
            var versionAttr = type.GetCustomAttribute<VersionAttribute>();
            Assert.NotNull(displayNameAttr);
            Assert.NotNull(versionAttr);
        }

        [Fact]
        public void DisplayNameAttribute_CanBeAppliedToClass()
        {
            var type = typeof(SampleClass);
            var attribute = type.GetCustomAttribute<DisplayNameAttribute>();
            Assert.NotNull(attribute);
        }

        [Fact]
        public void DisplayNameAttribute_CanBeAppliedToMethod()
        {
            var method = typeof(SampleClass).GetMethod("TestMethod");
            var attribute = method.GetCustomAttribute<DisplayNameAttribute>();
            Assert.NotNull(attribute);
        }

        [Fact]
        public void DisplayNameAttribute_CanBeAppliedToProperty()
        {
            var prop = typeof(SampleClass).GetProperty("Number");
            var attribute = prop.GetCustomAttribute<DisplayNameAttribute>();
            Assert.NotNull(attribute);
        }
    }
}
