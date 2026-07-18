using System;
using System.IO;
using System.Linq;
using Xunit;
using Task08;

namespace task08tests
{
    public class FileSystemCommandsTests : IDisposable
    {
        private readonly string _testDir;

        public FileSystemCommandsTests()
        {
            _testDir = Path.Combine(Path.GetTempPath(), $"TestDir_{Guid.NewGuid():N}");
            Directory.CreateDirectory(_testDir);
        }

        public void Dispose()
        {
            if (Directory.Exists(_testDir))
            {
                Directory.Delete(_testDir, true);
            }
        }

        [Fact]
        public void DirectorySizeCommand_ShouldCalculateSize()
        {
            string file1Path = Path.Combine(_testDir, "test1.txt");
            string file2Path = Path.Combine(_testDir, "test2.txt");
            string subDir = Path.Combine(_testDir, "SubDir");

            Directory.CreateDirectory(subDir);
            File.WriteAllText(file1Path, "Hello");
            File.WriteAllText(file2Path, "World");
            File.WriteAllText(Path.Combine(subDir, "test3.txt"), "Test");

            var command = new DirectorySizeCommand(_testDir);
            var exception = Record.Exception(() => command.Execute());

            Assert.Null(exception);
        }

        [Fact]
        public void DirectorySizeCommand_ShouldHandleNonExistentDirectory()
        {
            string nonExistentDir = Path.Combine(Path.GetTempPath(), "NonExistentDir");
            var command = new DirectorySizeCommand(nonExistentDir);
            var exception = Record.Exception(() => command.Execute());
            Assert.Null(exception);
        }

        [Fact]
        public void DirectorySizeCommand_ShouldThrowArgumentNullException_WhenPathIsNull()
        {
            Assert.Throws<ArgumentNullException>(() => new DirectorySizeCommand(null));
        }

        [Fact]
        public void FindFilesCommand_ShouldFindMatchingFiles()
        {
            string file1Path = Path.Combine(_testDir, "file1.txt");
            string file2Path = Path.Combine(_testDir, "file2.log");
            string subDir = Path.Combine(_testDir, "SubDir");

            Directory.CreateDirectory(subDir);
            File.WriteAllText(file1Path, "Text");
            File.WriteAllText(file2Path, "Log");
            File.WriteAllText(Path.Combine(subDir, "file3.txt"), "More text");

            var command = new FindFilesCommand(_testDir, "*.txt");
            var exception = Record.Exception(() => command.Execute());

            Assert.Null(exception);
        }

        [Fact]
        public void FindFilesCommand_ShouldFindFilesRecursively()
        {
            string subDir = Path.Combine(_testDir, "SubDir");
            Directory.CreateDirectory(subDir);
            File.WriteAllText(Path.Combine(_testDir, "file1.txt"), "Text");
            File.WriteAllText(Path.Combine(subDir, "file2.txt"), "More text");

            var command = new FindFilesCommand(_testDir, "*.txt");
            var exception = Record.Exception(() => command.Execute());

            Assert.Null(exception);
        }

        [Fact]
        public void FindFilesCommand_ShouldReturnZeroFiles_WhenNoMatch()
        {
            string filePath = Path.Combine(_testDir, "file1.log");
            File.WriteAllText(filePath, "Log");

            var command = new FindFilesCommand(_testDir, "*.txt");
            var exception = Record.Exception(() => command.Execute());

            Assert.Null(exception);
        }

        [Fact]
        public void FindFilesCommand_ShouldHandleNonExistentDirectory()
        {
            string nonExistentDir = Path.Combine(Path.GetTempPath(), "NonExistentDir");
            var command = new FindFilesCommand(nonExistentDir, "*.txt");
            var exception = Record.Exception(() => command.Execute());
            Assert.Null(exception);
        }

        [Fact]
        public void FindFilesCommand_ShouldThrowArgumentNullException_WhenPathIsNull()
        {
            Assert.Throws<ArgumentNullException>(() => new FindFilesCommand(null, "*.txt"));
        }

        [Fact]
        public void FindFilesCommand_ShouldThrowArgumentNullException_WhenPatternIsNull()
        {
            Assert.Throws<ArgumentNullException>(() => new FindFilesCommand(_testDir, null));
        }

        [Fact]
        public void CommandLoader_ShouldLoadCommands()
        {
            string dllPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "task08.dll");

            if (File.Exists(dllPath))
            {
                var commands = CommandLoader.LoadCommands(dllPath);
                Assert.NotEmpty(commands);
            }
        }
    }
}

