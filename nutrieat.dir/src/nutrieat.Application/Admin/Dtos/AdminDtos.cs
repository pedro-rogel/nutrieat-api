using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace nutrieat.dir.src.nutrieat.Application.Admin.Dtos
{
    public sealed class AdminRequestDto
    {
        [Required(ErrorMessage = "O Campo {0} não pode ser vazio ou nulo")]
        public string Name {get;set;} = string.Empty;

        [Required(ErrorMessage = "O Campo {0} não pode ser vazio ou nulo")]
        public string DocumentPerson {get; set;} = string.Empty;

        [Required(ErrorMessage = "O Campo {0} não pode ser vazio ou nulo")]
        public string PhoneNumber {get; set;} = string.Empty;

        [Required(ErrorMessage = "O Campo {0} não pode ser vazio ou nulo"), EmailAddress]
        public string Email {get;set;} = string.Empty;

        [Required(ErrorMessage = "O Campo {0} não pode ser vazio ou nulo")]
        public string Password {get;set;} = string.Empty;

        [Required(ErrorMessage = "O Campo {0} não pode ser vazio ou nulo")]
        public int CanteenId {get; set;}
    }


    public sealed record AdminResultDto(int Id, string Name,  string Email, int? CanteenId);
}