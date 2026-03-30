using System;

namespace CinemaApp
{
    public class CinemaSession
    {
        private int[,] seats;
        private double price;

        public CinemaSession(int[,] seats, double price)
        {
            if (seats == null || seats.Length == 0)
                throw new ArgumentException("Зал не задан");

            if (price < 0)
                throw new ArgumentException("Цена не может быть отрицательной");

            //this.seats = seats;
            //this.price = price;

            ValidateSeats();
        }

        private void ValidateSeats()
        {
            foreach (int seat in seats)
            {
                if (seat != 0 && seat != 1)
                    throw new ArgumentException("Некорректные данные");
            }
        }

        public int GetFreeSeats()
        {
            int count = 0;

            foreach (int seat in seats)
                if (seat == 0)
                    count++;

            return count;
        }

        public double GetOccupiedPercentage()
        {
            int total = seats.Length;
            int occupied = 0;

            foreach (int seat in seats)
                if (seat == 1)
                    occupied++;

            return Math.Round((double)occupied / total * 100, 2);
        }

        public double GetRevenue()
        {
            int occupied = 0;

            foreach (int seat in seats)
                if (seat == 1)
                    occupied++;

            return occupied * price;
        }
    }
}