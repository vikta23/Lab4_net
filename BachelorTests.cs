using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using StudentApp;

namespace StudentApp.Tests
{
    [TestClass]
    public class BachelorTests
    {
        [TestMethod]
        public void Constructor_ShouldSetPropertiesCorrectly()
        {
            var bachelor = new Bachelor("Іван Іванов", "ФІТ", 2, 30);
            Assert.AreEqual("Іван Іванов", bachelor.FullName);
            Assert.AreEqual("ФІТ", bachelor.Faculty);
            Assert.AreEqual(2, bachelor.Course);
            Assert.AreEqual(30, bachelor.CreditsPerSemester);
        }

        [TestMethod]
        public void AddGrade_ShouldAddAndCalculateAverageCorrectly()
        {
            var bachelor = new Bachelor("Олена", "КН", 3, 25);
            bachelor.AddGrade(80);
            bachelor.AddGrade(90);
            Assert.AreEqual(85, bachelor.CalculateAverageGrade());
        }

        [TestMethod]
        public void GetRating_ShouldCalculateCorrectly()
        {
            var bachelor = new Bachelor("Тарас", "ФІТ", 4, 30);
            bachelor.AddGrade(90);
            bachelor.AddGrade(60); // середній бал = 75
            double expected = 75 * 30 / 30.0;
            Assert.AreEqual(expected, bachelor.GetRating(), 0.01);
        }

        [TestMethod]
        [ExpectedException(typeof(System.ArgumentException))]
        public void CreditsPerSemester_ShouldThrowIfZero()
        {
            var b = new Bachelor("Іван", "ФІ", 1, 0);
        }

        [TestMethod]
        [ExpectedException(typeof(System.ArgumentException))]
        public void AddGrade_ShouldThrowIfInvalid()
        {
            var bachelor = new Bachelor("Анна", "ФІ", 1, 20);
            bachelor.AddGrade(-10);
        }
    }
}

