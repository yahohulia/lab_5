using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using BLL.Models;

namespace AdditionalEntitiesTests
{
    [TestClass]
    public class StudentTests
    {
        [TestMethod]
        public void Student_CanGraduate_FifthYear_ReturnsTrue()
        {
            // Arrange (Підготовка)
            var student = new Student("Іванов", "Іван", 5, "KB100", true, "MT001");

            // Act (Виконання)
            bool canGraduate = student.CanGraduate();

            // Assert (Перевірка)
            Assert.IsTrue(canGraduate);
        }

        [TestMethod]
        public void Student_CanGraduate_SixthYear_ReturnsTrue()
        {
            // Arrange (Підготовка)
            var student = new Student("Іванов", "Іван", 6, "KB100", true, "MT001");

            // Act (Виконання)
            bool canGraduate = student.CanGraduate();

            // Assert (Перевірка)
            Assert.IsTrue(canGraduate);
        }

        [TestMethod]
        public void Student_CanGraduate_ThirdYear_ReturnsFalse()
        {
            // Arrange (Підготовка)
            var student = new Student("Іванов", "Іван", 3, "KB100");

            // Act (Виконання)
            bool canGraduate = student.CanGraduate();

            // Assert (Перевірка)
            Assert.IsFalse(canGraduate);
        }

        [TestMethod]
        public void Student_Graduate_FifthYear_ReturnsSuccessMessage()
        {
            // Arrange (Підготовка)
            var student = new Student("Іванов", "Іван", 5, "KB100", true, "MT001");

            // Act (Виконання)
            string result = student.Graduate();

            // Assert (Перевірка)
            Assert.IsTrue(result.Contains("Іван"));
            Assert.IsTrue(result.Contains("Іванов"));
            Assert.IsTrue(result.Contains("KB100"));
            Assert.IsTrue(result.Contains("випустився"));
        }

        [TestMethod]
        public void Student_Graduate_ThirdYear_ThrowsException()
        {
            // Arrange (Підготовка)
            var student = new Student("Іванов", "Іван", 3, "KB100");

            // Act & Assert (Перевірка винятку)
            Assert.ThrowsException<InvalidOperationException>(() =>
            {
                student.Graduate();
            });
        }

        [TestMethod]
        public void Student_Constructor_WithMilitaryService_RequiresMilitaryTicketNumber()
        {
            // Arrange & Act & Assert (Перевірка винятку)
            Assert.ThrowsException<ArgumentException>(() =>
            {
                new Student("Іванов", "Іван", 5, "KB100", true, null);
            });
        }

        [TestMethod]
        public void Student_Constructor_InvalidCourse_ThrowsException()
        {
            // Arrange & Act & Assert (Перевірка винятку)
            Assert.ThrowsException<ArgumentException>(() =>
            {
                new Student("Іванов", "Іван", 7, "KB100");
            });
        }

        [TestMethod]
        public void Student_Constructor_EmptyName_ThrowsException()
        {
            // Arrange & Act & Assert (Перевірка винятку)
            Assert.ThrowsException<ArgumentException>(() =>
            {
                new Student("", "Іван", 5, "KB100");
            });
        }
    }
}

