using Capuno_FixItFelix_Project.Model.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Capuno_FixItFelix_Project.Models
{
    // The conversation thread under a ticket - covers both the "Reply" and
    // "Message" ideas from the earlier structure (kept as one class, one name).
    [Table("Replies")]
    public class Reply
    {
        // ---------- Fields / Properties ----------

        [Key]
        public int ReplyId { get; set; }

        [Required]
        public int TicketId { get; set; }

        [Required]
        public int SenderId { get; set; }

        [Required]
        public string Message { get; private set; }

        // true = only visible to Agent/Admin. false = visible to the Customer too.
        public bool IsInternalNote { get; private set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey(nameof(TicketId))]
        public virtual Ticket Ticket { get; set; }

        [ForeignKey(nameof(SenderId))]
        public virtual User Sender { get; set; }

        public virtual ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();

        // ---------- Behaviors / Methods ----------

        public static Reply CreateCustomerReply(int ticketId, int customerId, string message)
        {
            return new Reply
            {
                TicketId = ticketId,
                SenderId = customerId,
                Message = message,
                IsInternalNote = false
            };
        }

        public static Reply CreateAgentReply(int ticketId, int agentId, string message, bool isInternalNote)
        {
            return new Reply
            {
                TicketId = ticketId,
                SenderId = agentId,
                Message = message,
                IsInternalNote = isInternalNote
            };
        }

        public void AttachFile(string fileName, string filePath, long fileSizeBytes)
        {
            Attachments.Add(new Attachment
            {
                ReplyId = ReplyId,
                FileName = fileName,
                FilePath = filePath,
                FileSizeBytes = fileSizeBytes
            });
        }
    }
}
