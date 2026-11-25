using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using nutrieat.API.src.ApiDbContext;
using nutrieat.dir.src.nutrieat.Application.Admin.Interface;
using nutrieat.dir.src.nutrieat.Domain.Admin;

namespace nutrieat.dir.src.nutrieat.Infrastructure.Admin.Repository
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