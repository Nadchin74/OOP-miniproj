using System;
using Cinema.Domain;
using Cinema.Domain.Exceptions; // Підключили нашу нову помилку
using Xunit;

namespace Cinema.Tests
{
    public class BookingTests
    {
        [Fact]
        public void BookSeat_ShouldSucceed_WhenSeatIsAvailable()
        {
            // Arrange
            var movie = new Movie("Dune: Part Two", 166);
            var session = new Session(movie, DateTime.Now.AddDays(1), 50);
            int seatToBook = 15;
            string customer = "Ivan Petrenko";

            // Act
            var ticket = session.BookSeat(seatToBook, customer);

            // Assert
            Assert.NotNull(ticket);
            Assert.Equal(seatToBook, ticket.SeatNumber);
            Assert.Equal(customer, ticket.CustomerName);
            Assert.False(session.IsSeatAvailable(seatToBook));
        }

        [Fact]
        public void BookSeat_ShouldThrowException_WhenSeatIsAlreadyBooked()
        {
            // Arrange
            var movie = new Movie("Dune: Part Two", 166);
            var session = new Session(movie, DateTime.Now.AddDays(1), 50);
            int seatToBook = 15;
            session.BookSeat(seatToBook, "Ivan Petrenko"); 

            // Act & Assert 
            // Тепер тест очікує нашу кастомну помилку SeatUnavailableException
            var exception = Assert.Throws<SeatUnavailableException>(() => 
                session.BookSeat(seatToBook, "Anna Kos")
            );

            Assert.Equal(seatToBook, exception.SeatNumber);
        }
    }
}