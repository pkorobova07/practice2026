using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using Task02;

namespace task02tests
{
    public class StudentServiceTests
    {
        private List<Student> _testStudents;
        private StudentService _service;

        public StudentServiceTests()
        {
            _testStudents = new List<Student>
            {
                new Student { Name = "Иван", Faculty = "ФИТ", Grades = new List<int> { 5, 4, 5 } },
                new Student { Name = "Анна", Faculty = "ФИТ", Grades = new List<int> { 3, 4, 3 } },
                new Student { Name = "Петр", Faculty = "Экономика", Grades = new List<int> { 5, 5, 5 } },
                new Student { Name = "Мария", Faculty = "ФИТ", Grades = new List<int> { 4, 5, 4 } },
                new Student { Name = "Ольга", Faculty = "Экономика", Grades = new List<int> { 4, 4, 4 } }
            };
            _service = new StudentService(_testStudents);
        }

        [Fact]
        public void GetStudentsByFaculty_ReturnsCorrectStudents()
        {
            string faculty = "ФИТ";
            var result = _service.GetStudentsByFaculty(faculty).ToList();
            Assert.Equal(3, result.Count);
            Assert.All(result, s => Assert.Equal(faculty, s.Faculty));
        }

        [Fact]
        public void GetStudentsByFaculty_ReturnsEmpty_WhenFacultyNotFound()
        {
            string faculty = "Несуществующий";
            var result = _service.GetStudentsByFaculty(faculty).ToList();
            Assert.Empty(result);
        }

        [Fact]
        public void GetStudentsWithMinAverageGrade_ReturnsCorrectStudents()
        {
            double minAverage = 4.0;
            var result = _service.GetStudentsWithMinAverageGrade(minAverage).ToList();
            Assert.All(result, s => Assert.True(s.Grades.Average() >= minAverage));
        }

        [Fact]
        public void GetStudentsWithMinAverageGrade_ReturnsEmpty_WhenNoStudentsMatch()
        {
            double minAverage = 6.0;
            var result = _service.GetStudentsWithMinAverageGrade(minAverage).ToList();
            Assert.Empty(result);
        }

        [Fact]
        public void GetStudentsOrderedByName_ReturnsStudentsInAlphabeticalOrder()
        {
            var result = _service.GetStudentsOrderedByName().ToList();
            var expected = _testStudents.OrderBy(s => s.Name).ToList();
            Assert.Equal(expected.Select(s => s.Name), result.Select(s => s.Name));
        }

        [Fact]
        public void GroupStudentsByFaculty_ReturnsCorrectGroups()
        {
            var result = _service.GroupStudentsByFaculty();
            Assert.Equal(2, result.Count);
            Assert.Equal(3, result["ФИТ"].Count());
            Assert.Equal(2, result["Экономика"].Count());
        }

        [Fact]
        public void GetFacultyWithHighestAverageGrade_ReturnsCorrectFaculty()
        {

            var result = _service.GetFacultyWithHighestAverageGrade();

            Assert.Equal("Экономика", result);
        }
    }
}
