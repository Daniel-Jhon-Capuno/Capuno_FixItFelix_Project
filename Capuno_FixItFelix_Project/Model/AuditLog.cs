using Capuno_FixItFelix_Project.Model.Users;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Capuno_FixItFelix_Project.Models
{
    // Tracks meaningful actions across the system (who did what, when) -
    // e.g. "Admin deactivated Agent John", "Agent escalated TCK-1042".
    [Table("AuditLogs")]
    public class AuditLog
    {
        // ---------- Fields / Properties ----------

        [Key]
        public int AuditLogId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public AuditActionType Action { get; set; }

        // Name of the entity affected, e.g. "Ticket", "User" - kept as plain text
        // so this class doesn't need to know about every other Model.
        [Required, MaxLength(50)]
        public string EntityName { get; set; }

        [Required]
        public int EntityId { get; set; }

        [MaxLength(300)]
        public string Details { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.Now;

        [ForeignKey(nameof(UserId))]
        public virtual User User { get; set; }

        // ---------- Behaviors / Methods ----------

        public static AuditLog Record(User actor, AuditActionType action, string entityName, int entityId, string details = null)
        {
            return new AuditLog
            {
                UserId = actor.UserId,
                Action = action,
                EntityName = entityName,
                EntityId = entityId,
                Details = details
            };
        }

        public override string ToString()
        {
            return $"[{Timestamp:g}] {EntityName} #{EntityId} - {Action}" + (Details != null ? $" ({Details})" : "");
        }
    }
}
