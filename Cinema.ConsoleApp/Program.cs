using System;
using System.Collections.Generic;
using System.Linq;
using Cinema.Domain;
using Cinema.Infrastructure;

namespace Cinema.ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Cinema Booking System (Lab 35) ===");

            // Ініціалізація інфраструктури
            ISessionRepository repository = new FileSessionRepository();
            List<Session> sessions = repository.LoadAll();

            // USE CASE 1: Додавання сеансу (якщо база порожня)
            if (!sessions.Any())
            {
                Console.WriteLine("Database is empty. Generating default sessions...");
                var movie1 = new Movie("Dune: Part Two", 166);
                var movie2 = new Movie("Oppenheimer", 180);

                sessions.Add(new Session(movie1, DateTime.Now.AddHours(2), 50));
                sessions.Add(new Session(movie2, DateTime.Now.AddDays(1), 30));
                
                repository.SaveAll(sessions);
            }

            // USE CASE 2: Перегляд розкладу (Використання LINQ)
            Console.WriteLine("\n--- Available Sessions (LINQ Filtered) ---");
            // Знайти сеанси, які ще не почалися, і відсортувати їх за часом
            var upcomingSessions = sessions
                .Where(s => s.StartTime > DateTime.Now)
                .OrderBy(s => s.StartTime)
                .ToList();

            for (int i = 0; i < upcomingSessions.Count; i++)
            {
                var s = upcomingSessions[i];
                int availableSeats = s.TotalSeats - s.BookedSeats.Count;
                Console.WriteLine($"[{i}] {s.Movie.Title} | Starts: {s.StartTime} | Free Seats: {availableSeats}");
            }

            // USE CASE 3: Бронювання квитка
            Console.WriteLine("\n--- Booking a Ticket ---");
            var selectedSession = upcomingSessions.First(); // Беремо перший-ліпший сеанс для прикладу
            int seatToBook = 10;

            try
            {
                if (selectedSession.IsSeatAvailable(seatToBook))
                {
                    var ticket = selectedSession.BookSeat(seatToBook, "Ivan Petrenko");
                    Console.WriteLine($"[SUCCESS] Booked seat {ticket.SeatNumber} for {ticket.CustomerName} on '{selectedSession.Movie.Title}'.");
                    
                    // Зберігаємо зміни у файл! (Persistence)
                    repository.SaveAll(sessions);
                    Console.WriteLine("Changes saved to database (cinema_data.json).");
                }
                else
                {
                    Console.WriteLine($"[ERROR] Seat {seatToBook} is already booked.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] {ex.Message}");
            }
        }
    }
}