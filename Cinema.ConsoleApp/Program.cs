using System;
using Cinema.Domain;

namespace Cinema.ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Cinema Booking System ===");

            // Створюємо тестові дані
            var movie = new Movie("Dune: Part Two", 166);
            var session = new Session(movie, DateTime.Now.AddDays(1), 50);

            Console.WriteLine($"Session created: {session.Movie.Title} at {session.StartTime}");
            Console.WriteLine($"Total seats: {session.TotalSeats}");

            try
            {
                // Успішне бронювання
                var ticket1 = session.BookSeat(10, "Ivan Petrenko");
                Console.WriteLine($"[SUCCESS] Booked seat {ticket1.SeatNumber} for {ticket1.CustomerName}");

                // Спроба забронювати те саме місце (сценарій помилки)
                Console.WriteLine("Attempting to book seat 10 again...");
                var ticket2 = session.BookSeat(10, "Anna Ivanova");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] {ex.Message}");
            }

            Console.ReadLine();
        }
    }
}