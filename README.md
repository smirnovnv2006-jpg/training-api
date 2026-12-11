# TrainingApi — журнал тренировок

ASP.NET Core Web API + Vue.js + PostgreSQL. Итоговое задание.

## Функционал

- **Программы тренировок** — CRUD, флаг активности.
- **Упражнения** — привязка к программе, запрет создания для неактивных программ.
- **Активности** — записи тренировок по дням с ограничением 1440 минут в сутки.
- **Итоги дня** — стикер-индикатор (жёлтый < 30 мин, зелёный 30–90, красный > 90).
- **Итоги месяца** — суммарные минуты и количество записей.

## Технологический стек

- .NET 10, ASP.NET Core Web API
- Entity Framework Core + Npgsql (PostgreSQL)
- Vue 3 (локально, без CDN)
- Swagger/OpenAPI с XML-документацией

## Как запустить

1. Установи .NET 10 SDK и PostgreSQL.
2. Создай базу `TrainingDb`.
3. В `appsettings.json` укажи строку подключения:
   ```json
   "ConnectionStrings": {
     "Training": "Host=localhost;Database=TrainingDb;Username=postgres;Password=твой_пароль"
   }
