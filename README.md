# Document Manager API

Простой ASP.NET Core Web API для управления документами с JWT-аутентификацией и ролями.

## Что умеет
- регистрация пользователя
- вход и получение JWT
- роли: Admin, Manager, User
- список документов по ролям
- создание документов для Admin/Manager
- soft delete документов

## Запуск

```bash
dotnet restore DocumentManagerApi.csproj
dotnet build DocumentManagerApi.csproj
dotnet run --project DocumentManagerApi.csproj
```

База создаётся автоматически при старте через `Database.Migrate()`.


## Тестовые аккаунты

Проект сам создаёт тестовые учётные записи:

- `admin` / `Admin123!`
- `manager` / `Manager123!`
- `user` / `User123!`

## Пример регистрации

`POST /api/auth/register`

```json
{
  "username": "ivanov",
  "password": "SecurePass123!"
}
```

## Пример входа

`POST /api/auth/login`

```json
{
  "username": "ivanov",
  "password": "SecurePass123!"
}
```

## Пример создания документа

`POST /api/documents`

```json
{
  "title": "Новый документ",
  "content": "Содержание документа...",
  "isPublic": false
}
```