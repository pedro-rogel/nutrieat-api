using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using nutrieat.dir.src.nutrieat.Application.Admin.Interface;
using nutrieat.dir.src.nutrieat.Domain.Models.Admin;
using nutrieat.dir.src.nutrieat.Infrastructure.Persistence;

namespace nutrieat.dir.src.nutrieat.Infrastructure.Repositorys.Admin
{
    public sealed class AdminRepository(ApiDbContext db, IPasswordHasher<AdminModel> passwordHasher) : IAdminRepository
    {
        private readonly ApiDbContext _db =  db;
        private readonly IPasswordHasher<AdminModel> _passwordHasher = passwordHasher;

        public Task<bool> CanteenExistAsync(int canteenId, CancellationToken ct)
        {
           return _db.CantennModel.AsNoTracking().AnyAsync(val => val.Id == canteenId, ct);
        }

        public  Task<bool> EmailAlreadyExistAsync(string email, CancellationToken ct)
        {
            var normalizedEmail = email.ToLowerInvariant();

            return _db.AdminModel.AsNoTracking().AnyAsync(val => val.AdminEmail.ToLower() == normalizedEmail, ct);
        }

        public async Task RegisterAdminAsyc(AdminModel admin, string password, CancellationToken ct)
        {
            admin.AdminPassword = _passwordHasher.HashPassword(admin, password);
            _db.AdminModel.Add(admin);
            await _db.SaveChangesAsync(ct);
        }

    
    }
}