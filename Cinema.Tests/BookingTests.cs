using System;
using Cinema.Domain;
using Xunit;

namespace Cinema.Tests
{
    public class BookingTests
    {
        [Fact]
        public void BookSeat_ShouldSucceed_WhenSeatIsAvailable()
        {
            // Arrange (Налаштування)
            var movie = new Movie("Dune: Part Two", 166);
            var session = new Session(movie, DateTime.Now.AddDays(1), 50);
            int seatToBook = 15;
            string customer = "Ivan Petrenko";

            // Act (Дія)
            var ticket = session.BookSeat(seatToBook, customer);

            // Assert (Перевірка результату)
            Assert.NotNull(ticket);
            Assert.Equal(seatToBook, ticket.SeatNumber);
            Assert.Equal(customer, ticket.CustomerName);
            Assert.False(session.IsSeatAvailable(seatToBook)); // Місце тепер має бути зайняте
        }

        [Fact]
        public void BookSeat_ShouldThrowException_WhenSeatIsAlreadyBooked()
        {
            // Arrange
            var movie = new Movie("Dune: Part Two", 166);
            var session = new Session(movie, DateTime.Now.AddDays(1), 50);
            int seatToBook = 15;
            session.BookSeat(seatToBook, "Ivan Petrenko"); // Перше бронювання

            // Act & Assert (Очікуємо помилку при повторному бронюванні)
            var exception = Assert.Throws<InvalidOperationException>(() => 
                session.BookSeat(seatToBook, "Anna Kos")
            );

            Assert.Contains("is not available", exception.Message);
        }
    }
}