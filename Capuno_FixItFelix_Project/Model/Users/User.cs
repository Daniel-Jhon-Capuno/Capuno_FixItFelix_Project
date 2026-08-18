using Capuno_FixItFelix_Project.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Capuno_FixItFelix_Project.Model.Users
{

    public abstract class User
    {
        // ---------- Fields / Properties (shared by every user type) ----------

        [Key]
        public int UserId { get; set; }

        [Required, MaxLength(100)]
        public string FullName { get; set; }

        [Required, MaxLength(150)]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

        public virtual ICollection<Reply> Replies { get; set; } = new List<Reply>();

        // ---------- Behaviors / Methods (shared) ----------

        public bool VerifyPassword(string plainPassword)
        {
            return BCrypt.Net.BCrypt.Verify(plainPassword, PasswordHash);
        }

        public void SetPassword(string plainPassword)
        {
            if (string.IsNullOrWhiteSpace(plainPassword) || plainPassword.Length < 8)
                throw new ArgumentException("Password must be at least 8 characters.");

            PasswordHash = BCrypt.Net.BCrypt.HashPassword(plainPassword);
        }

        public bool CanLogIn() => IsActive;

        public void Deactivate() => IsActive = false;

        public void Reactivate() => IsActive = true;

      
        public abstract string GetRoleName();

       
        public abstract string GetDashboardView();
    }
}
