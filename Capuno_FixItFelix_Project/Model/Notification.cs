using Capuno_FixItFelix_Project.Model.Users;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Capuno_FixItFelix_Project.Models
{
    [Table("Notifications")]
    public class Notification
    {
        // ---------- Fields / Properties ----------

        [Key]
        public int NotificationId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required, MaxLength(250)]
        public string Message { get; set; }

        [Required]
        public NotificationType Type { get; set; }

        public int? TicketId { get; set; }

        public bool IsRead { get; private set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [ForeignKey(nameof(UserId))]
        public virtual User User { get; set; }

        [ForeignKey(nameof(TicketId))]
        public virtual Ticket Ticket { get; set; }

        // ---------- Behaviors / Methods ----------

        public void MarkAsRead() => IsRead = true;

        public static Notification For(User user, string message, NotificationType type, int? ticketId = null)
        {
            return new Notification
            {
                UserId = user.UserId,
                Message = message,
                Type = type,
                TicketId = ticketId
            };
        }
    }
}
