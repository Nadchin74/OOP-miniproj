using System.Collections.Generic;

namespace Cinema.Domain
{
    // Патерн Repository: абстрагуємо роботу з даними
    public interface ISessionRepository
    {
        void SaveAll(IEnumerable<Session> sessions);
        List<Session> LoadAll();
    }
}