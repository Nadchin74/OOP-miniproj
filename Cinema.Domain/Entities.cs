using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Cinema.Domain
{
    public class Movie
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        // Додано = string.Empty, щоб прибрати warning
        public string Title { get; set; } = string.Empty; 
        public int DurationMinutes { get; set; }

        public Movie() { } // Для JSON

        public Movie(string title, int durationMinutes)
        {
            Title = title;
            DurationMinutes = durationMinutes;
        }
    }

    public class Session
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        // Додано = null!, щоб сказати компілятору, що ми гарантуємо наявність значення
        public Movie Movie { get; set; } = null!; 
        public DateTime StartTime { get; set; }
        public int TotalSeats { get; set; }
        
        [JsonInclude]
        public List<int> BookedSeats = new List<int>();

        public Session() { } // Для JSON

        public Session(Movie movie, DateTime startTime, int totalSeats)
        {
            Movie = movie;
            StartTime = startTime;
            TotalSeats = totalSeats;
        }

        public bool IsSeatAvailable(int seatNumber)
        {
            return seatNumber > 0 && seatNumber <= TotalSeats && !BookedSeats.Contains(seatNumber);
        }

        public Ticket BookSeat(int seatNumber, string customerName)
        {
            if (!IsSeatAvailable(seatNumber))
                throw new InvalidOperationException($"Seat {seatNumber} is not available.");

            BookedSeats.Add(seatNumber);
            return new Ticket(this, seatNumber, customerName);
        }
    }

    public class Ticket
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public int SeatNumber { get; set; }
        // Додано = string.Empty, щоб прибрати warning
        public string CustomerName { get; set; } = string.Empty; 

        public Ticket() { } // Для JSON

        internal Ticket(Session session, int seatNumber, string customerName)
        {
            SeatNumber = seatNumber;
            CustomerName = customerName;
        }
    }
}