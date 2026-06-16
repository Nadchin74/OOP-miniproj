using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Cinema.Domain;

namespace Cinema.Infrastructure
{
    public class FileSessionRepository : ISessionRepository
    {
        private readonly string _filePath = "cinema_data.json";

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
                return new List<Session>(); // Якщо файлу ще немає, повертаємо порожній список
            }

            var json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<Session>>(json) ?? new List<Session>();
        }
    }
}