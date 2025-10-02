using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentApp.Tests
{
    [TestClass]
    public class MasterTests
    {
        [TestMethod]
        public void Constructor_ShouldSetPropertiesCorrectly()
        {
            var master = new Master("Марія", "ФІТ", 5, "AI дослідження", 3);
            Assert.AreEqual("Марія", master.FullName);
            Assert.AreEqual("ФІТ", master.Faculty);
            Assert.AreEqual(5, master.Course);
            Assert.AreEqual("AI дослідження", master.ThesisTopic);
            Assert.AreEqual(3, master.PublicationsCount);
        }

        [TestMethod]
        public void GetRating_ShouldCalculateCorrectly()
        {
            var master = new Master("Сергій", "ФІ", 5, "Нейромережі", 2);
            master.AddGrade(80);
            master.AddGrade(90); // середній бал = 85
            double expected = 2 * 10 + 85;
            Assert.AreEqual(expected, master.GetRating(), 0.01); // точність порівняння
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void PublicationsCount_ShouldThrowIfNegative()
        {
            var m = new Master("Катерина", "ФІ", 4, "Криптографія", -1);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void ThesisTopic_ShouldThrowIfEmpty()
        {
            var m = new Master("Олександр", "ФІ", 4, "", 2);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void AddGrade_ShouldThrowIfOver100()
        {
            var master = new Master("Дарія", "ФІ", 4, "Data Science", 1);
            master.AddGrade(120);
        }
    }
}
