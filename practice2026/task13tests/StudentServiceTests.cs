using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Xunit;
using task13;

namespace task13tests
{
    public class StudentServiceTests : IDisposable
    {
        private readonly string _testFilePath;
        private readonly StudentService _service;
        private readonly Student _testStudent;

        public StudentServiceTests()
        {
            _testFilePath = Path.Combine(Path.GetTempPath(), $"student_{Guid.NewGuid()}.json");
            _service = new StudentService();

            _testStudent = new Student
            {
                FirstName = "Иван",
                LastName = "Петров",
                BirthDate = new DateTime(2000, 5, 15),
                Grades = new List<Subject>
                {
                    new Subject { Name = "Математика", Grade = 5 },
                    new Subject { Name = "Физика", Grade = 4 },
                    new Subject { Name = "Информатика", Grade = 5 }
                }
            };
        }

        public void Dispose()
        {
            if (File.Exists(_testFilePath))
            {
                File.Delete(_testFilePath);
            }
        }

        [Fact]
        public void SerializeStudent_ReturnsValidJson()
        {
            var json = _service.SerializeStudent(_testStudent);

            Assert.Contains("Иван", json);
            Assert.Contains("Петров", json);
            Assert.Contains("15.05.2000", json);
            Assert.Contains("Математика", json);
            Assert.Contains("5", json);
        }

        [Fact]
        public void SerializeStudent_IgnoresNullValues()
        {
            var student = new Student
            {
                FirstName = "Тест",
                LastName = null,
                BirthDate = DateTime.Now,
                Grades = null
            };

            var json = _service.SerializeStudent(student);

            Assert.DoesNotContain("LastName", json);
            Assert.DoesNotContain("Grades", json);
        }

        [Fact]
        public void DeserializeStudent_ReturnsCorrectObject()
        {
            var json = _service.SerializeStudent(_testStudent);
            var student = _service.DeserializeStudent(json);

            Assert.Equal(_testStudent.FirstName, student.FirstName);
            Assert.Equal(_testStudent.LastName, student.LastName);
            Assert.Equal(_testStudent.BirthDate.Date, student.BirthDate.Date);
            Assert.Equal(_testStudent.Grades.Count, student.Grades.Count);
            Assert.Equal(_testStudent.Grades[0].Name, student.Grades[0].Name);
            Assert.Equal(_testStudent.Grades[0].Grade, student.Grades[0].Grade);
        }

        [Fact]
        public void DeserializeStudent_ThrowsException_ForInvalidJson()
        {
            string invalidJson = "{ invalid json }";

            Assert.Throws<InvalidOperationException>(() => _service.DeserializeStudent(invalidJson));
        }

        [Fact]
        public void SaveToFile_CreatesFileWithCorrectContent()
        {
            _service.SaveToFile(_testStudent, _testFilePath);

            Assert.True(File.Exists(_testFilePath));

            var content = File.ReadAllText(_testFilePath);
            Assert.Contains("Иван", content);
            Assert.Contains("Петров", content);
        }

        [Fact]
        public void LoadFromFile_ReturnsCorrectStudent()
        {
            _service.SaveToFile(_testStudent, _testFilePath);
            var student = _service.LoadFromFile(_testFilePath);

            Assert.Equal(_testStudent.FirstName, student.FirstName);
            Assert.Equal(_testStudent.LastName, student.LastName);
            Assert.Equal(_testStudent.BirthDate.Date, student.BirthDate.Date);
            Assert.Equal(_testStudent.Grades.Count, student.Grades.Count);
        }

        [Fact]
        public void LoadFromFile_ThrowsException_WhenFileNotFound()
        {
            string nonExistentPath = Path.Combine(Path.GetTempPath(), "non_existent_file.json");

            Assert.Throws<FileNotFoundException>(() => _service.LoadFromFile(nonExistentPath));
        }

        [Fact]
        public void Student_WithEmptyGrades_SerializesCorrectly()
        {
            var student = new Student
            {
                FirstName = "Тест",
                LastName = "Тестов",
                BirthDate = DateTime.Now,
                Grades = new List<Subject>()
            };

            var json = _service.SerializeStudent(student);
            var deserialized = _service.DeserializeStudent(json);

            Assert.Empty(deserialized.Grades);
        }

        [Fact]
        public void Student_WithNullGrades_SerializesAndDeserializesCorrectly()
        {
            var student = new Student
            {
                FirstName = "Тест",
                LastName = "Тестов",
                BirthDate = DateTime.Now,
                Grades = null
            };

            var json = _service.SerializeStudent(student);
            var deserialized = _service.DeserializeStudent(json);

            Assert.Null(deserialized.Grades);
        }

        [Fact]
        public void DateTimeConverter_FormatsDateCorrectly()
        {
            var date = new DateTime(1999, 12, 31);
            var student = new Student
            {
                FirstName = "Тест",
                LastName = "Тестов",
                BirthDate = date,
                Grades = new List<Subject>()
            };

            var json = _service.SerializeStudent(student);

            Assert.Contains("31.12.1999", json);
        }

        [Fact]
        public void SerializeAndDeserialize_MaintainsAllProperties()
        {
            var json = _service.SerializeStudent(_testStudent);
            var deserialized = _service.DeserializeStudent(json);

            Assert.Equal(_testStudent.FirstName, deserialized.FirstName);
            Assert.Equal(_testStudent.LastName, deserialized.LastName);
            Assert.Equal(_testStudent.BirthDate.Date, deserialized.BirthDate.Date);

            for (int i = 0; i < _testStudent.Grades.Count; i++)
            {
                Assert.Equal(_testStudent.Grades[i].Name, deserialized.Grades[i].Name);
                Assert.Equal(_testStudent.Grades[i].Grade, deserialized.Grades[i].Grade);
            }
        }
    }
}

