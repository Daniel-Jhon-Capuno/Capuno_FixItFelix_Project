using Capuno_FixItFelix_Project.Models;
using System.Collections.Generic;
using System.Linq;

namespace Capuno_FixItFelix_Project.Model.Users
{
    // Admin-specific data and behavior. Inherits everything from User
    // (login, password handling, notifications) and adds admin-only actions.
    public class Admin : User
    {
        // ---------- Fields / Properties ----------

        // Optional: track what kind of admin this is (e.g. "Supervisor") if you
        // ever need finer distinction later without a full Permission system.
        public string Title { get; set; } = "Administrator";

        // ---------- Behaviors / Methods ----------

        public void DeactivateUser(User user) => user.Deactivate();

        public void ReactivateUser(User user) => user.Reactivate();

        public Category CreateCategory(string name, string description = null)
        {
            return new Category { Name = name, Description = description };
        }

        // Reassigns a ticket to a different agent - the Admin-level override version
        // of the same action a StaffAgent can also do for their own tickets.
        public void ReassignTicket(Ticket ticket, StaffAgent newAgent)
        {
            ticket.Reassign(newAgent);
        }

        // Simple system-wide snapshot used to feed the reporting dashboard.
        public (int total, int open, int resolved) SummarizeTickets(IEnumerable<Ticket> allTickets)
        {
            var tickets = allTickets.ToList();
            int open = tickets.Count(t => t.Status != TicketStatus.Resolved && t.Status != TicketStatus.Closed);
            int resolved = tickets.Count(t => t.Status == TicketStatus.Resolved || t.Status == TicketStatus.Closed);
            return (tickets.Count, open, resolved);
        }

        // ---------- Polymorphism overrides ----------

        public override string GetRoleName() => "Admin";

        public override string GetDashboardView() => "AdminDashboardView";
    }
}
