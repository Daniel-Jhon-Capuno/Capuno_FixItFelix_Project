using Capuno_FixItFelix_Project.Models;
using System;
using System.Collections.Generic;

namespace Capuno_FixItFelix_Project.Model.Users
{
    // Customer - submits and tracks tickets. Inherits User's login/notification
    // behavior and adds everything related to being the person asking for help.
    public class Customer : User
    {
        // ---------- Fields / Properties ----------

        public virtual ICollection<Ticket> TicketsSubmitted { get; set; } = new List<Ticket>();

        // ---------- Behaviors / Methods ----------

        // Use case: "create support ticket". Generates the ticket number too,
        // so the caller (Controller) para di mag worry about that detail.
        public Ticket SubmitTicket(string subject, string description, Category category, TicketPriority priority = TicketPriority.Medium)
        {
            var ticket = new Ticket
            {
                TicketNumber = GenerateTicketNumber(),
                Subject = subject,
                Description = description,
                CategoryId = category.CategoryId,
                Category = category,
                CustomerId = UserId,
                Priority = priority
            };

            TicketsSubmitted.Add(ticket);
            return ticket;
        }

        // Use case: "rate resolution"
        public void RateTicket(Ticket ticket, int stars, string comment = null)
        {
            if (ticket.CustomerId != UserId)
                throw new InvalidOperationException("You can only rate your own tickets.");

            ticket.Rate(stars, comment);
        }

        // Use case: "reply/add information"
        public Reply ReplyToTicket(Ticket ticket, string message)
        {
            if (ticket.CustomerId != UserId)
                throw new InvalidOperationException("You can only reply to your own tickets.");

            return Reply.CreateCustomerReply(ticket.TicketId, UserId, message);
        }

        private string GenerateTicketNumber()
        {
            // Simple, readable format: TCK-yyMMdd-XXXX (random 4 digits).
            // Swap this out for a database-driven auto-increment if you prefer.
            var random = new Random().Next(1000, 9999);
            return $"TCK-{DateTime.Now:yyMMdd}-{random}";
        }

        // ---------- Polymorphism overrides ----------

        public override string GetRoleName() => "Customer";

        public override string GetDashboardView() => "CustomerDashboardView";
    }
}
