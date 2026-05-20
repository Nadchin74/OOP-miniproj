using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Cinema.Domain;

namespace Cinema.Infrastructure
{
    public class FileSessionRepository : ISessionRepository
    {
        private readonly string _filePath;

        // Додали конструктор, який дозволяє вказати кастомний шлях (для тестів),
        // але за замовчуванням використовує "cinema_data.json"
        public FileSessionRepository(string filePath = "cinema_data.json")
        {
            _filePath = filePath;
        }

        public void SaveAll(IEnumerable<Session> sessions)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(sessions, options);
            File.WriteAllText(_filePath, json);
        }

        public List<Session> LoadAll()
        {
            if (!File.Exists(_filePath))
            {
                return new List<Session>();
            }

            var json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<Session>>(json) ?? new List<Session>();
        }
    }
}