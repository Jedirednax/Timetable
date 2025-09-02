using Microsoft.VisualStudio.TestTools.UnitTesting;
using VarsityCalender.Modles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VarsityCalender.Modles.Tests
{
    [TestClass()]
    public class DayTests
    {
        [TestMethod()]
        public void DayTest()
        {

        }

        [TestMethod()]
        public void DayTest1()
        {

        }

        [TestMethod()]
        public void WeekOffSetTest()
        {
            // Act
            Day day = new Day(DateTime.Today);
            int result = day.WeekDayNum();

            // Assert
            Assert.AreEqual((int)DateTime.Now.DayOfWeek, result);
        }

        [TestMethod()]
        public void WeekDayNumTest()
        {

        }

        [TestMethod()]
        public void FetchDaysTest()
        {

        }

        [TestMethod()]
        public void ToStringTest()
        {

        }
    }
}