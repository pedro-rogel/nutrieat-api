using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using nutrieat.dir.src.nutrieat.Domain.Models.Admin;

namespace nutrieat.dir.src.nutrieat.Application.Auth.Dtos
{
    public sealed record AuthLoginDto
    {
        [Required(ErrorMessage = "The {0} field is required.")]
        [EmailAddress(ErrorMessage = "The {0} field  has an invalid format.")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        [StringLength(100, ErrorMessage = "The {0} field must be between {2} and {1} characters long.")]
        public string? Password { get; set; }
    }

    public sealed record AuthRegisterDto
    {
        [Required(ErrorMessage = "The field {0} cant be empty")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "The field {0} cant be empty")]
        public string Document { get; set; } = string.Empty;

        [Required(ErrorMessage = "The field {0} cant be empty")]
        [EmailAddress(ErrorMessage = "The {0} field  has an invalid format.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "The field {0} cant be empty")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "The field {0} cant be empty")]
        public string PhoneNumber { get; set; } = string.Empty;

    }
}