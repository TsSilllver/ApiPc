# API для управления товарами и категориями


## Требования для запуска

- .NET 10.0 SDK
- PostgreSQL
- Visual Studio 22/26


## Установка

1. Клонируйте репозиторий
2. Создайте базу данных PostgreSQL с именем `ApiPcDb`
3. Обновите строку подключения в `appsettings.json`
4. Выполните миграцию:
```powershell
dotnet ef migrations add Init
dotnet ef database update