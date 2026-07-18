using System;
using System.Linq;
using Xunit;
using Task05;

namespace task05tests
{
    public class ClassAnalyzerTests
    {
        [Fact]
        public void GetPublicMethods_ReturnsCorrectMethods()
        {
            var analyzer = new ClassAnalyzer(typeof(TestClass));
            var methods = analyzer.GetPublicMethods();
            Assert.Contains("Method", methods);
            Assert.Contains("MethodWithParams", methods);
            Assert.Contains("StaticMethod", methods);
            Assert.DoesNotContain("PrivateMethod", methods);
        }

        [Fact]
        public void GetPublicMethods_ReturnsNotEmpty()
        {
            var analyzer = new ClassAnalyzer(typeof(object));
            var methods = analyzer.GetPublicMethods();
            Assert.NotEmpty(methods);
        }

        [Fact]
        public void GetMethodParams_ReturnsCorrectParams()
        {
            var analyzer = new ClassAnalyzer(typeof(TestClass));
            var paramsList = analyzer.GetMethodParams("MethodWithParams").ToList();
            Assert.Contains("String name", paramsList);
            Assert.Contains("Int32 age", paramsList);
            Assert.Contains("Return: Int32", paramsList);
        }

        [Fact]
        public void GetMethodParams_ReturnsEmpty_WhenMethodNotFound()
        {
            var analyzer = new ClassAnalyzer(typeof(TestClass));
            var paramsList = analyzer.GetMethodParams("NonExistentMethod").ToList();
            Assert.Empty(paramsList);
        }

        [Fact]
        public void GetMethodParams_ReturnsOnlyReturnType_WhenNoParams()
        {
            var analyzer = new ClassAnalyzer(typeof(TestClass));
            var paramsList = analyzer.GetMethodParams("Method").ToList();
            Assert.Contains("Return: Void", paramsList);
            Assert.Single(paramsList);
        }

        [Fact]
        public void GetAllFields_IncludesPrivateFields()
        {
            var analyzer = new ClassAnalyzer(typeof(TestClass));
            var fields = analyzer.GetAllFields();
            Assert.Contains("PublicField", fields);
            Assert.Contains("_privateField", fields);
        }

        [Fact]
        public void GetAllFields_ReturnsEmpty_WhenNoFields()
        {
            var analyzer = new ClassAnalyzer(typeof(object));
            var fields = analyzer.GetAllFields();
            Assert.Empty(fields);
        }

        [Fact]
        public void GetProperties_ReturnsCorrectProperties()
        {
            var analyzer = new ClassAnalyzer(typeof(TestClass));
            var properties = analyzer.GetProperties();
            Assert.Contains("Property", properties);
            Assert.Contains("PrivateProperty", properties);
        }

        [Fact]
        public void GetProperties_ReturnsEmpty_WhenNoProperties()
        {
            var analyzer = new ClassAnalyzer(typeof(object));
            var properties = analyzer.GetProperties();
            Assert.Empty(properties);
        }

        [Fact]
        public void HasAttribute_ReturnsTrue_WhenClassHasAttribute()
        {
            var analyzer = new ClassAnalyzer(typeof(AttributedClass));
            bool hasAttribute = analyzer.HasAttribute<SerializableAttribute>();
            Assert.True(hasAttribute);
        }

        [Fact]
        public void HasAttribute_ReturnsTrue_ForObsoleteAttribute()
        {
            var analyzer = new ClassAnalyzer(typeof(ObsoleteClass));
            bool hasAttribute = analyzer.HasAttribute<ObsoleteAttribute>();
            Assert.True(hasAttribute);
        }

        [Fact]
        public void HasAttribute_ReturnsFalse_WhenClassDoesNotHaveAttribute()
        {
            var analyzer = new ClassAnalyzer(typeof(TestClass));
            bool hasAttribute = analyzer.HasAttribute<SerializableAttribute>();
            Assert.False(hasAttribute);
        }

        [Fact]
        public void HasAttribute_ReturnsFalse_ForNonAttributedClass()
        {
            var analyzer = new ClassAnalyzer(typeof(string));
            bool hasAttribute = analyzer.HasAttribute<ObsoleteAttribute>();
            Assert.False(hasAttribute);
        }

        [Fact]
        public void Constructor_ThrowsArgumentNullException_WhenTypeIsNull()
        {
            Assert.Throws<ArgumentNullException>(() => new ClassAnalyzer(null));
        }

        [Fact]
        public void GetPublicMethods_ReturnsDistinctMethodNames()
        {
            var analyzer = new ClassAnalyzer(typeof(TestClass));
            var methods = analyzer.GetPublicMethods().ToList();
            Assert.Equal(methods.Distinct().Count(), methods.Count);
        }

        [Fact]
        public void GetMethodParams_HandlesStaticMethods()
        {
            var analyzer = new ClassAnalyzer(typeof(TestClass));
            var paramsList = analyzer.GetMethodParams("StaticMethod").ToList();
            Assert.Contains("Return: Void", paramsList);
        }
    }
}
