using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using BLL;
using BLL.Interfaces;
using BLL.Models;

namespace AdditionalEntitiesTests
{
    public class MockStudentRepository : IStudentRepository
    {
        private readonly List<Student> _students;

        public MockStudentRepository(List<Student> students)
        {
            _students = students;
        }

        public List<Student> GetAllStudents()
        {
            return _students;
        }

        public void SaveStudents(List<Student> students)
        {
            // Не використовується в тестах
        }
    }

    [TestClass]
    public class StudentServiceTests
    {
        [TestMethod]
        public void CountFifthYearStudentsWithMilitaryService_WithMatchingStudents_ReturnsCorrectCount()
        {
            // Arrange (Підготовка)
            var students = new List<Student>
            {
                new Student("Іванов", "Іван", 5, "KB100", true, "MT001"),
                new Student("Петров", "Петро", 5, "KB101", true, "MT002"),
                new Student("Сидоров", "Сидір", 4, "KB102", true, "MT003"),
                new Student("Коваленко", "Олександр", 5, "KB103", false, null)
            };

            IStudentRepository repository = new MockStudentRepository(students);
            StudentService service = new StudentService(repository);

            // Act (Виконання)
            int count = service.CountFifthYearStudentsWithMilitaryService();

            // Assert (Перевірка)
            Assert.AreEqual(2, count);
        }

        [TestMethod]
        public void CountFifthYearStudentsWithMilitaryService_NoMatchingStudents_ReturnsZero()
        {
            // Arrange (Підготовка)
            var students = new List<Student>
            {
                new Student("Іванов", "Іван", 4, "KB100", true, "MT001"),
                new Student("Петров", "Петро", 5, "KB101", false, null)
            };

            IStudentRepository repository = new MockStudentRepository(students);
            StudentService service = new StudentService(repository);

            // Act (Виконання)
            int count = service.CountFifthYearStudentsWithMilitaryService();

            // Assert (Перевірка)
            Assert.AreEqual(0, count);
        }

        [TestMethod]
        public void CountFifthYearStudentsWithMilitaryService_EmptyList_ReturnsZero()
        {
            // Arrange (Підготовка)
            var students = new List<Student>();
            IStudentRepository repository = new MockStudentRepository(students);
            StudentService service = new StudentService(repository);

            // Act (Виконання)
            int count = service.CountFifthYearStudentsWithMilitaryService();

            // Assert (Перевірка)
            Assert.AreEqual(0, count);
        }

        [TestMethod]
        public void GetFifthYearStudentsWithMilitaryService_WithMatchingStudents_ReturnsCorrectList()
        {
            // Arrange (Підготовка)
            var student1 = new Student("Іванов", "Іван", 5, "KB100", true, "MT001");
            var student2 = new Student("Петров", "Петро", 5, "KB101", true, "MT002");
            var student3 = new Student("Сидоров", "Сидір", 4, "KB102", true, "MT003");

            var students = new List<Student> { student1, student2, student3 };
            IStudentRepository repository = new MockStudentRepository(students);
            StudentService service = new StudentService(repository);

            // Act (Виконання)
            var result = service.GetFifthYearStudentsWithMilitaryService();

            // Assert (Перевірка)
            Assert.AreEqual(2, result.Count);
            Assert.IsTrue(result.Contains(student1));
            Assert.IsTrue(result.Contains(student2));
            Assert.IsFalse(result.Contains(student3));
        }

        [TestMethod]
        public void GetFifthYearStudentsWithMilitaryService_NoMatchingStudents_ReturnsEmptyList()
        {
            // Arrange (Підготовка)
            var students = new List<Student>
            {
                new Student("Іванов", "Іван", 4, "KB100", true, "MT001"),
                new Student("Петров", "Петро", 5, "KB101", false, null)
            };

            IStudentRepository repository = new MockStudentRepository(students);
            StudentService service = new StudentService(repository);

            // Act (Виконання)
            var result = service.GetFifthYearStudentsWithMilitaryService();

            // Assert (Перевірка)
            Assert.AreEqual(0, result.Count);
        }
    }
}

