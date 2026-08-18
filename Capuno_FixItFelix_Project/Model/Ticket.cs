using Capuno_FixItFelix_Project.Model.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Capuno_FixItFelix_Project.Models
{
    [Table("Tickets")]
    public class Ticket
    {
        // ---------- Fields / Properties ----------

        [Key]
        public int TicketId { get; set; }

        [Required, MaxLength(20)]
        public string TicketNumber { get; set; }

        [Required, MaxLength(150)]
        public string Subject { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public TicketStatus Status { get; private set; } = TicketStatus.New;

        [Required]
        public TicketPriority Priority { get; set; } = TicketPriority.Medium;

        [Required]
        public int CategoryId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        public int? AssignedAgentId { get; private set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? ClaimedAt { get; private set; }

        public DateTime? ResolvedAt { get; private set; }

        public DateTime? ClosedAt { get; private set; }

        [Range(1, 5)]
        public int? Rating { get; private set; }

        [MaxLength(500)]
        public string RatingComment { get; private set; }

        // Navigation properties - typed to the specific subclasses now that we have inheritance.
        [ForeignKey(nameof(CategoryId))]
        public virtual Category Category { get; set; }

        [ForeignKey(nameof(CustomerId))]
        public virtual Customer Customer { get; set; }

        [ForeignKey(nameof(AssignedAgentId))]
        public virtual StaffAgent AssignedAgent { get; set; }

        public virtual ICollection<Reply> Replies { get; set; } = new List<Reply>();

        public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

        // ---------- Behaviors / Methods ----------

        public void Claim(StaffAgent agent)
        {
            if (AssignedAgentId != null)
                throw new InvalidOperationException("This ticket has already been claimed.");

            AssignedAgentId = agent.UserId;
            ClaimedAt = DateTime.Now;
            Status = TicketStatus.InProgress;
        }

        public void Reassign(StaffAgent newAgent)
        {
            AssignedAgentId = newAgent.UserId;
            ClaimedAt = DateTime.Now;
        }

        public void Escalate(Admin toSupervisor = null)
        {
            Priority = TicketPriority.Urgent;
            // Escalating to a supervisor keeps them informed via a notification
            // rather than reassigning outright - the agent typically stays owner.
        }

        public void UpdateStatus(TicketStatus newStatus)
        {
            if (!CanTransitionTo(newStatus))
                throw new InvalidOperationException($"Cannot move ticket from {Status} to {newStatus}.");

            Status = newStatus;

            if (newStatus == TicketStatus.Resolved)
                ResolvedAt = DateTime.Now;
            else if (newStatus == TicketStatus.Closed)
                ClosedAt = DateTime.Now;
        }

        private bool CanTransitionTo(TicketStatus newStatus)
        {
            return (Status, newStatus) switch
            {
                (TicketStatus.New, TicketStatus.Open) => true,
                (TicketStatus.Open, TicketStatus.InProgress) => true,
                (TicketStatus.InProgress, TicketStatus.PendingCustomer) => true,
                (TicketStatus.InProgress, TicketStatus.Resolved) => true,
                (TicketStatus.PendingCustomer, TicketStatus.InProgress) => true,
                (TicketStatus.PendingCustomer, TicketStatus.Resolved) => true,
                (TicketStatus.Resolved, TicketStatus.Closed) => true,
                (TicketStatus.Resolved, TicketStatus.InProgress) => true,
                _ => false
            };
        }

        public void Rate(int stars, string comment = null)
        {
            if (Status != TicketStatus.Resolved && Status != TicketStatus.Closed)
                throw new InvalidOperationException("A ticket can only be rated after it is resolved.");
            if (stars < 1 || stars > 5)
                throw new ArgumentOutOfRangeException(nameof(stars), "Rating must be between 1 and 5.");

            Rating = stars;
            RatingComment = comment;
        }

        public bool IsOverdue()
        {
            if (Category?.TargetResponseHours == null) return false;
            if (Status == TicketStatus.Resolved || Status == TicketStatus.Closed) return false;

            var deadline = CreatedAt.AddHours(Category.TargetResponseHours.Value);
            return DateTime.Now > deadline;
        }
    }
}
