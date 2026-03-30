using Microsoft.VisualStudio.TestTools.UnitTesting;
using CinemaApp;

namespace CinemaTests
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void Test_FreeSeats()
        {
            int[,] seats = { { 1, 0, 1 }, { 0, 0, 1 }, { 1, 1, 0 } };
            var session = new CinemaSession(seats, 100);

            Assert.AreEqual(4, session.GetFreeSeats());
        }

        [TestMethod]
        public void Test_FullHall()
        {
            int[,] seats = { { 1, 1 }, { 1, 1 } };
            var session = new CinemaSession(seats, 100);

            Assert.AreEqual(0, session.GetFreeSeats());
        }

        [TestMethod]
        public void Test_EmptyHall()
        {
            int[,] seats = { { 0, 0, 0 }, { 0, 0, 0 } };
            var session = new CinemaSession(seats, 100);

            Assert.AreEqual(6, session.GetFreeSeats());
        }

        [TestMethod]
        public void Test_Percentage()
        {
            int[,] seats = { { 1, 0 }, { 1, 0 } };
            var session = new CinemaSession(seats, 100);

            Assert.AreEqual(50, session.GetOccupiedPercentage(), 0.01);
        }

        [TestMethod]
        public void Test_Revenue()
        {
            int[,] seats = { { 1, 1 }, { 0, 1 } };
            var session = new CinemaSession(seats, 100);

            Assert.AreEqual(300, session.GetRevenue());
        }

        [TestMethod]
        [ExpectedException(typeof(System.ArgumentException))]
        public void Test_InvalidData()
        {
            int[,] seats = { { 1, 2 }, { 0, -1 } };
            var session = new CinemaSession(seats, 100);

            session.GetFreeSeats();
        }
    }
}