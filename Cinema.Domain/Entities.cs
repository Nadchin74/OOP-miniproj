using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Cinema.Domain.Exceptions; // Підключили папку з нашою помилкою

namespace Cinema.Domain
{
    public class Movie
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = string.Empty; 
        public int DurationMinutes { get; set; }

        public Movie() { } 

        public Movie(string title, int durationMinutes)
        {
            Title = title;
            DurationMinutes = durationMinutes;
        }
    }

    public class Session
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Movie Movie { get; set; } = null!; 
        public DateTime StartTime { get; set; }
        public int TotalSeats { get; set; }
        
        [JsonInclude]
        public List<int> BookedSeats = new List<int>();

        public Session() { } 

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
                throw new SeatUnavailableException(seatNumber); // Наша власна помилка

            BookedSeats.Add(seatNumber);
            return new Ticket(this, seatNumber, customerName);
        }
    }

    public class Ticket
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public int SeatNumber { get; set; }
        public string CustomerName { get; set; } = string.Empty; 

        public Ticket() { } 

        internal Ticket(Session session, int seatNumber, string customerName)
        {
            SeatNumber = seatNumber;
            CustomerName = customerName;
        }
    }
}