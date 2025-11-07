//Models/User.cs

using System;
using System.ComponentModel.DataAnnotations;

namespace form_api_next_js.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Nama { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; } // NOTE: simpan hash, bukan plain text (lihat catatan)

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
