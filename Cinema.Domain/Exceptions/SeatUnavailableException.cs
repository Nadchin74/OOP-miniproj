using System;

namespace Cinema.Domain.Exceptions
{
    // Власна помилка (Custom Exception) для бізнес-логіки
    public class SeatUnavailableException : Exception
    {
        public int SeatNumber { get; }

        public SeatUnavailableException(int seatNumber) 
            : base($"Seat {seatNumber} is not available for booking.")
        {
            SeatNumber = seatNumber;
        }
    }
}