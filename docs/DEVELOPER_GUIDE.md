# Інструкція розробника (Developer Guide)

## Архітектура (Clean Architecture)
- **Cinema.Domain:** Містить бізнес-логіку (`Movie`, `Session`, `Ticket`), абстракції (`ISessionRepository`) та власні винятки (`SeatUnavailableException`).
- **Cinema.Application:** Призначений для сервісів застосунку (в поточній версії логіка викликається напряму з ConsoleApp).
- **Cinema.Infrastructure:** Відповідає за збереження даних. Містить `FileSessionRepository` (читання та запис у JSON).
- **Cinema.ConsoleApp:** Точка входу в програму (UI шар).

## Робота з тестами
Для перевірки коду використовується фреймворк xUnit. Для запуску виконайте в корені проєкту:
`dotnet test`