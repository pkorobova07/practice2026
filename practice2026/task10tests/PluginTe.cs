using System;
using System.Reflection;
using task10;
using Xunit;

namespace task10tests
{
    public class PluginTests
    {
        [Fact]
        public void PluginA_ShouldImplementIPlugin()
        {
            var plugin = new PluginA();
            Assert.IsAssignableFrom<IPlugin>(plugin);
        }

        [Fact]
        public void PluginA_ShouldHavePluginLoadAttribute()
        {
            var type = typeof(PluginA);
            var attr = type.GetCustomAttribute<PluginLoadAttribute>();
            Assert.NotNull(attr);
        }

        [Fact]
        public void PluginB_ShouldImplementIPlugin()
        {
            var plugin = new PluginB();
            Assert.IsAssignableFrom<IPlugin>(plugin);
        }

        [Fact]
        public void PluginC_ShouldHaveDependencyOnPluginA()
        {
            var type = typeof(PluginC);
            var attr = type.GetCustomAttribute<PluginLoadAttribute>();
            Assert.NotNull(attr);
            Assert.Contains("PluginA", attr.Dependencies);
        }

        [Fact]
        public void PluginD_ShouldHaveDependenciesOnPluginAAndPluginB()
        {
            var type = typeof(PluginD);
            var attr = type.GetCustomAttribute<PluginLoadAttribute>();
            Assert.NotNull(attr);
            Assert.Contains("PluginA", attr.Dependencies);
            Assert.Contains("PluginB", attr.Dependencies);
        }

        [Fact]
        public void PluginA_Execute_ShouldNotThrowException()
        {
            var plugin = new PluginA();
            var exception = Record.Exception(() => plugin.Execute());
            Assert.Null(exception);
        }

        [Fact]
        public void PluginB_Execute_ShouldNotThrowException()
        {
            var plugin = new PluginB();
            var exception = Record.Exception(() => plugin.Execute());
            Assert.Null(exception);
        }

        [Fact]
        public void PluginC_Execute_ShouldNotThrowException()
        {
            var plugin = new PluginC();
            var exception = Record.Exception(() => plugin.Execute());
            Assert.Null(exception);
        }

        [Fact]
        public void PluginD_Execute_ShouldNotThrowException()
        {
            var plugin = new PluginD();
            var exception = Record.Exception(() => plugin.Execute());
            Assert.Null(exception);
        }

        [Fact]
        public void PluginA_ShouldHaveName()
        {
            var plugin = new PluginA();
            Assert.Equal("PluginA", plugin.Name);
        }

        [Fact]
        public void PluginB_ShouldHaveName()
        {
            var plugin = new PluginB();
            Assert.Equal("PluginB", plugin.Name);
        }

        [Fact]
        public void PluginC_ShouldHaveName()
        {
            var plugin = new PluginC();
            Assert.Equal("PluginC", plugin.Name);
        }

        [Fact]
        public void PluginD_ShouldHaveName()
        {
            var plugin = new PluginD();
            Assert.Equal("PluginD", plugin.Name);
        }
    }
}
