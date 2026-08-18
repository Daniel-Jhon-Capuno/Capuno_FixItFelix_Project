using Capuno_FixItFelix_Project.Model.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace Capuno_FixItFelix_Project.Models
{
    [Table("Categories")]
    public class Category
    {
        // ---------- Fields / Properties ----------

        [Key]
        public int CategoryId { get; set; }

        [Required, MaxLength(80)]
        public string Name { get; set; }

        [MaxLength(250)]
        public string Description { get; set; }

        public int? TargetResponseHours { get; set; }

        public bool IsActive { get; set; } = true;

        public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();

        public virtual ICollection<StaffAgent> Agents { get; set; } = new List<StaffAgent>();

        // ---------- Behaviors / Methods ----------

        public void AddAgent(StaffAgent agent)
        {
            agent.DepartmentId = CategoryId;
            if (!Agents.Contains(agent))
                Agents.Add(agent);
        }

        public void RemoveAgent(StaffAgent agent)
        {
            agent.DepartmentId = null;
            Agents.Remove(agent);
        }

        public int CountOpenTickets()
        {
            return Tickets.Count(t => t.Status != TicketStatus.Resolved && t.Status != TicketStatus.Closed);
        }
    }
}
