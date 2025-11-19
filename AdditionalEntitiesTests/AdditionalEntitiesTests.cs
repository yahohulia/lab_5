using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using BLL.Models;

namespace AdditionalEntitiesTests
{
    [TestClass]
    public class AdditionalEntitiesTests
    {
        [TestMethod]
        public void FootballPlayer_TryPractice_WithBall_PracticeSuccessful()
        {
            // Arrange (Підготовка)
            var player = new FootballPlayer("Мессі", "Ліонель");
            bool hasBall = true;

            // Act (Виконання)
            bool result = player.TryPractice(hasBall);

            // Assert (Перевірка)
            Assert.IsTrue(result);
            Assert.IsTrue(player.HasBall);
        }

        [TestMethod]
        public void FootballPlayer_TryPractice_WithoutBall_PracticeFailed()
        {
            // Arrange (Підготовка)
            var player = new FootballPlayer("Роналду", "Кріштіану");
            bool hasBall = false;

            // Act (Виконання)
            bool result = player.TryPractice(hasBall);

            // Assert (Перевірка)
            Assert.IsFalse(result);
            Assert.IsFalse(player.HasBall);
        }

        [TestMethod]
        public void Lawyer_TryPractice_WithInternship_PracticeSuccessful()
        {
            // Arrange (Підготовка)
            var lawyer = new Lawyer("Шевченко", "Андрій");
            bool isInternshipActive = true;

            // Act (Виконання)
            bool result = lawyer.TryPractice(isInternshipActive);

            // Assert (Перевірка)
            Assert.IsTrue(result);
            Assert.IsTrue(lawyer.IsInternshipActive);
        }

        [TestMethod]
        public void Lawyer_TryPractice_WithoutInternship_PracticeFailed()
        {
            // Arrange (Підготовка)
            var lawyer = new Lawyer("Петренко", "Олена");
            bool isInternshipActive = false;

            // Act (Виконання)
            bool result = lawyer.TryPractice(isInternshipActive);

            // Assert (Перевірка)
            Assert.IsFalse(result);
            Assert.IsFalse(lawyer.IsInternshipActive);
        }

        [TestMethod]
        public void FootballPlayer_RecitePoetry_ReturnsPoetryMessage()
        {
            // Arrange (Підготовка)
            var player = new FootballPlayer("Мессі", "Ліонель");

            // Act (Виконання)
            string result = player.RecitePoetry();

            // Assert (Перевірка)
            Assert.IsTrue(result.Contains("Мессі"));
            Assert.IsTrue(result.Contains("декламує вірші"));
        }

        [TestMethod]
        public void Lawyer_RecitePoetry_ReturnsPoetryMessage()
        {
            // Arrange (Підготовка)
            var lawyer = new Lawyer("Шевченко", "Андрій");

            // Act (Виконання)
            string result = lawyer.RecitePoetry();

            // Assert (Перевірка)
            Assert.IsTrue(result.Contains("Шевченко"));
            Assert.IsTrue(result.Contains("декламує вірші"));
        }
    }
}