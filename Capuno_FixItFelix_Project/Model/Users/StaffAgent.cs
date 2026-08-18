using Capuno_FixItFelix_Project.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace Capuno_FixItFelix_Project.Model.Users
{
    // Staff/Agent - handles tickets. Inherits User's login/notification behavior
    // and adds everything related to working a support queue.
    public class StaffAgent : User
    {
        // ---------- Fields / Properties ----------

        // Which department/category queue this agent belongs to.
        public int? DepartmentId { get; set; }

        [ForeignKey(nameof(DepartmentId))]
        public virtual Category Department { get; set; }

        public virtual ICollection<Ticket> TicketsAssigned { get; set; } = new List<Ticket>();

        // ---------- Behaviors / Methods ----------

        public void ClaimTicket(Ticket ticket) => ticket.Claim(this);

        public void UpdateTicketStatus(Ticket ticket, TicketStatus newStatus) => ticket.UpdateStatus(newStatus);

        public void EscalateTicket(Ticket ticket, Admin supervisor = null) => ticket.Escalate(supervisor);

        public Reply ReplyToCustomer(Ticket ticket, string message)
            => Reply.CreateAgentReply(ticket.TicketId, UserId, message, isInternalNote: false);

        public Reply AddInternalNote(Ticket ticket, string message)
            => Reply.CreateAgentReply(ticket.TicketId, UserId, message, isInternalNote: true);

        // How many tickets this agent currently has open - useful for "least busy" auto-assignment.
        public int CountActiveTickets()
        {
            return TicketsAssigned.Count(t => t.Status != TicketStatus.Resolved && t.Status != TicketStatus.Closed);
        }

        // ---------- Polymorphism overrides ----------

        public override string GetRoleName() => "Staff/Agent";

        public override string GetDashboardView() => "AgentDashboardView";
    }
}
