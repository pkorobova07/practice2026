using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Xunit;
using Task07; //к таску 9

namespace task07tests
{
    public class MetadataViewerTests
    {
        [Fact]
        public void Assembly_ShouldContainSampleClass()
        {
            var assembly = typeof(SampleClass).Assembly;
            var types = assembly.GetTypes().Where(t => t.Name == "SampleClass");
            Assert.NotEmpty(types);
        }

        [Fact]
        public void SampleClass_ShouldHaveDisplayNameAttribute()
        {
            var type = typeof(SampleClass);
            var attribute = type.GetCustomAttribute<DisplayNameAttribute>();
            Assert.NotNull(attribute);
            Assert.Equal("Пример класса", attribute.DisplayName);
        }

        [Fact]
        public void SampleClass_ShouldHaveVersionAttribute()
        {
            var type = typeof(SampleClass);
            var attribute = type.GetCustomAttribute<VersionAttribute>();
            Assert.NotNull(attribute);
            Assert.Equal(1, attribute.Major);
            Assert.Equal(0, attribute.Minor);
        }

        [Fact]
        public void SampleClass_ShouldHaveTestMethod()
        {
            var type = typeof(SampleClass);
            var method = type.GetMethod("TestMethod");
            Assert.NotNull(method);
        }

        [Fact]
        public void TestMethod_ShouldHaveDisplayNameAttribute()
        {
            var method = typeof(SampleClass).GetMethod("TestMethod");
            var attribute = method.GetCustomAttribute<DisplayNameAttribute>();
            Assert.NotNull(attribute);
            Assert.Equal("Тестовый метод", attribute.DisplayName);
        }

        [Fact]
        public void SampleClass_ShouldHaveNumberProperty()
        {
            var type = typeof(SampleClass);
            var property = type.GetProperty("Number");
            Assert.NotNull(property);
        }

        [Fact]
        public void NumberProperty_ShouldHaveDisplayNameAttribute()
        {
            var property = typeof(SampleClass).GetProperty("Number");
            var attribute = property.GetCustomAttribute<DisplayNameAttribute>();
            Assert.NotNull(attribute);
            Assert.Equal("Числовое свойство", attribute.DisplayName);
        }

        [Fact]
        public void SampleClass_ShouldHaveConstructor()
        {
            var type = typeof(SampleClass);
            var constructor = type.GetConstructor(Type.EmptyTypes);
            Assert.NotNull(constructor);
        }

        [Fact]
        public void Assembly_ShouldContainMetadataViewerTypes()
        {
            var assembly = typeof(SampleClass).Assembly;
            var types = assembly.GetTypes();
            Assert.NotEmpty(types);
        }
    }
}
