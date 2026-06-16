using System;
using System.Collections.Generic;
using System.Linq;
using Cinema.Domain;
using Xunit;

namespace Cinema.Tests
{
    public class Lab35Tests
    {
        [Fact]
        public void Linq_ShouldFilterUpcomingSessionsCorrectly()
        {
            // Arrange
            var pastSession = new Session(new Movie("Old Movie", 120), DateTime.Now.AddDays(-1), 50);
            var futureSession1 = new Session(new Movie("Future Movie 1", 120), DateTime.Now.AddDays(1), 50);
            var futureSession2 = new Session(new Movie("Future Movie 2", 120), DateTime.Now.AddDays(2), 50);
            
            var sessions = new List<Session> { futureSession2, pastSession, futureSession1 };

            // Act: Фільтруємо майбутні сеанси та сортуємо за часом (наш LINQ запит)
            var upcomingSessions = sessions
                .Where(s => s.StartTime > DateTime.Now)
                .OrderBy(s => s.StartTime)
                .ToList();

            // Assert
            Assert.Equal(2, upcomingSessions.Count); // Має знайти тільки 2 сеанси
            Assert.Equal("Future Movie 1", upcomingSessions[0].Movie.Title); // Має бути відсортовано
        }
    }
}