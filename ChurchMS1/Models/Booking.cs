using System;

namespace ChurchMS1.Models
{
    /// <summary>
    /// Transactional record that links a Client to a Service/Event item with a scheduled date.
    /// This is the missing "Staff operational" layer (schedule + assign).
    /// </summary>
    public class Booking
    {
        public int Id { get; set; }

        public int ClientId { get; set; }
        public int ServiceEventId { get; set; }

        public DateTime ScheduledDate { get; set; } = DateTime.Today;

        public string Notes { get; set; } = string.Empty;

        /// <summary>
        /// User.Id of the staff/admin who created the booking.
        /// </summary>
        public int CreatedByUserId { get; set; }

        /// <summary>
        /// User.Id of the staff member assigned to handle this booking.
        /// If null, the system treats it as assigned to the creator.
        /// </summary>
        public int? AssignedToUserId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// Marks whether this booking/task has been completed by staff.
        /// (Used by the Staff Dashboard "My Tasks" list.)
        /// </summary>
        public bool IsCompleted { get; set; } = false;

        /// <summary>
        /// When the booking was marked completed (if any).
        /// </summary>
        public DateTime? CompletedAt { get; set; }

        /// <summary>
        /// User.Id who marked the booking completed (if any).
        /// </summary>
        public int? CompletedByUserId { get; set; }
    }
}
