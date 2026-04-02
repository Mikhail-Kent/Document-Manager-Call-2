using DocumentManagerApi.Models;
using Microsoft.EntityFrameworkCore;

namespace DocumentManagerApi.Data
{
    public class SeedData
    {
        private readonly AppDbContext _db;
        private readonly Services.PasswordService _passwordService;

        public SeedData(AppDbContext db, Services.PasswordService passwordService)
        {
            _db = db;
            _passwordService = passwordService;
        }

        public async Task SeedAsync()
        {
            if (!await _db.Users.AnyAsync())
            {
                var admin = new AppUser
                {
                    Id = Guid.NewGuid().ToString(),
                    Username = "admin",
                    Role = "Admin",
                    CreatedAt = DateTime.UtcNow,
                    PasswordHash = _passwordService.HashPassword("Admin123!")
                };

                var manager = new AppUser
                {
                    Id = Guid.NewGuid().ToString(),
                    Username = "manager",
                    Role = "Manager",
                    CreatedAt = DateTime.UtcNow,
                    PasswordHash = _passwordService.HashPassword("Manager123!")
                };

                var user = new AppUser
                {
                    Id = Guid.NewGuid().ToString(),
                    Username = "user",
                    Role = "User",
                    CreatedAt = DateTime.UtcNow,
                    PasswordHash = _passwordService.HashPassword("User123!")
                };

                _db.Users.AddRange(admin, manager, user);
                await _db.SaveChangesAsync();
            }

            if (!await _db.Documents.AnyAsync())
            {
                var manager = await _db.Users.FirstAsync(x => x.Username == "manager");
                var admin = await _db.Users.FirstAsync(x => x.Username == "admin");

                _db.Documents.AddRange(
                    new Document
                    {
                        Title = "Отчет за март",
                        Content = "Публичный документ для примера.",
                        IsPublic = true,
                        IsDeleted = false,
                        OwnerId = manager.Id,
                        CreatedAt = DateTime.UtcNow.AddDays(-2)
                    },
                    new Document
                    {
                        Title = "План развития",
                        Content = "Закрытый документ для примера.",
                        IsPublic = false,
                        IsDeleted = false,
                        OwnerId = admin.Id,
                        CreatedAt = DateTime.UtcNow.AddDays(-1)
                    }
                );

                await _db.SaveChangesAsync();
            }
        }
    }
}
