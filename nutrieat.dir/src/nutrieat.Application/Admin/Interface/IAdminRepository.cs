


using nutrieat.dir.src.nutrieat.Domain.Models.Admin;

namespace nutrieat.dir.src.nutrieat.Application.Admin.Interface
{
    public interface IAdminRepository
    {
        Task RegisterAdminAsyc(AdminModel admin, string password, CancellationToken ct);

        Task<bool> CanteenExistAsync(int canteenId, CancellationToken ct);

        Task<bool> EmailAlreadyExistAsync(string email, CancellationToken ct);
     } }