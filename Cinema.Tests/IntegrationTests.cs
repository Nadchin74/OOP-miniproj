using System;
using System.Collections.Generic;
using System.IO;
using Cinema.Domain;
using Cinema.Domain.Exceptions;
using Cinema.Infrastructure;
using Xunit;

namespace Cinema.Tests
{
    public class IntegrationTests : IDisposable
    {
        private readonly string _testFilePath = "test_cinema_data.json";

        // Цей код виконується після кожного тесту, щоб прибрати за собою тестовий файл
        public void Dispose()
        {
            if (File.Exists(_testFilePath))
            {
                File.Delete(_testFilePath);
            }
        }

        [Fact]
        public void Repository_ShouldSaveAndLoadSessionsCorrectly()
        {
            // Arrange
            var repository = new FileSessionRepository(_testFilePath);
            var movie = new Movie("Test Movie", 100);
            var session = new Session(movie, DateTime.Now.AddDays(1), 10);
            session.BookSeat(5, "Test User"); // Бронюємо місце

            var sessionsToSave = new List<Session> { session };

            // Act
            repository.SaveAll(sessionsToSave);
            var loadedSessions = repository.LoadAll();

            // Assert
            Assert.Single(loadedSessions);
            Assert.Equal("Test Movie", loadedSessions[0].Movie.Title);
            Assert.Contains(5, loadedSessions[0].BookedSeats); // Перевіряємо, чи зберігся стан заброньованого місця
        }
        
        [Fact]
        public void BookSeat_ShouldThrowCustomException_WhenNegativeScenario()
        {
            // Перевірка негативного сценарію (сценарій помилок)
            var movie = new Movie("Error Movie", 90);
            var session = new Session(movie, DateTime.Now, 10);
            session.BookSeat(1, "User 1");

            // Намагаємось забронювати те саме місце
            Assert.Throws<SeatUnavailableException>(() => session.BookSeat(1, "User 2"));
        }
    }
}