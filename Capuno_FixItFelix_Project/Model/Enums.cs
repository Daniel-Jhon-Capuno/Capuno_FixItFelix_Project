namespace Capuno_FixItFelix_Project.Models
{
    public enum TicketStatus
    {
        New = 0,
        Open = 1,
        InProgress = 2,
        PendingCustomer = 3,
        Resolved = 4,
        Closed = 5
    }

    public enum TicketPriority
    {
        Low = 0,
        Medium = 1,
        High = 2,
        Urgent = 3
    }

    public enum NotificationType
    {
        NewTicket = 0,
        StatusChange = 1,
        NewReply = 2,
        TicketAssigned = 3,
        TicketEscalated = 4,
        TicketResolved = 5
    }

    // Used by AuditLog to describe what kind of action was taken.
    public enum AuditActionType
    {
        Created = 0,
        Updated = 1,
        Deleted = 2,
        StatusChanged = 3,
        Assigned = 4,
        Escalated = 5,
        LoggedIn = 6
    }
}
