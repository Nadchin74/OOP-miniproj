using System;
using System.Collections.Generic;
using System.Linq;

namespace Cinema.Domain
{
    public class Movie
    {
        public Guid Id { get; } = Guid.NewGuid();
        public string Title { get; private set; }
        public int DurationMinutes { get; private set; }

        public Movie(string title, int durationMinutes)
        {
            if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title cannot be empty");
            Title = title;
            DurationMinutes = durationMinutes;
        }
    }

    public class Session
    {
        public Guid Id { get; } = Guid.NewGuid();
        public Movie Movie { get; private set; }
        public DateTime StartTime { get; private set; }
        public int TotalSeats { get; private set; }
        
        private readonly List<int> _bookedSeats = new List<int>();
        public IReadOnlyList<int> BookedSeats => _bookedSeats.AsReadOnly();

        public Session(Movie movie, DateTime startTime, int totalSeats)
        {
            Movie = movie ?? throw new ArgumentNullException(nameof(movie));
            StartTime = startTime;
            TotalSeats = totalSeats;
        }

        public bool IsSeatAvailable(int seatNumber)
        {
            return seatNumber > 0 && seatNumber <= TotalSeats && !_bookedSeats.Contains(seatNumber);
        }

        public Ticket BookSeat(int seatNumber, string customerName)
        {
            if (!IsSeatAvailable(seatNumber))
            {
                throw new InvalidOperationException($"Seat {seatNumber} is not available.");
            }

            _bookedSeats.Add(seatNumber);
            return new Ticket(this, seatNumber, customerName);
        }
    }

    public class Ticket
    {
        public Guid Id { get; } = Guid.NewGuid();
        public Session Session { get; private set; }
        public int SeatNumber { get; private set; }
        public string CustomerName { get; private set; }

        internal Ticket(Session session, int seatNumber, string customerName)
        {
            Session = session;
            SeatNumber = seatNumber;
            CustomerName = customerName;
        }
    }
}