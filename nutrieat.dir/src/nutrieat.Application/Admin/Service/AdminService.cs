using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using nutrieat.dir.src.nutrieat.Application.Admin.Dtos;
using nutrieat.dir.src.nutrieat.Application.Admin.Excepetions;
using nutrieat.dir.src.nutrieat.Application.Admin.Interface;
using nutrieat.dir.src.nutrieat.Domain.Models.Admin;

namespace nutrieat.dir.src.nutrieat.Application.Admin.Service
{
    public class AdminService(IAdminRepository repository)
    {
        private readonly IAdminRepository _repository = repository;
        private readonly CancellationToken _ct = default;

        
        public async Task<AdminResultDto> RegisterAdminAsync(AdminRequestDto admin, CancellationToken ct)
        {
            if (!await _repository.CanteenExistAsync(admin.CanteenId, _ct)) throw new HasAnExistingCanteenException("");

            var email = admin.Email.Trim();

            if (!await _repository.EmailAlreadyExistAsync(email, _ct)) throw new AdminAlreadyExistException(email);



            var adminValue = new AdminModel
            {
                AdminName = admin.Name,
                AdminDocument = admin.DocumentPerson,
                AdminEmail = admin.Email,
                AdminPhoneNumber = admin.PhoneNumber,
                CanteenId = admin.CanteenId

            };
            await _repository.RegisterAdminAsyc(adminValue, admin.Password, ct = _ct);

            return new AdminResultDto(adminValue.Id, adminValue.AdminName, adminValue.AdminEmail, adminValue.CanteenId);
        }

    }
}