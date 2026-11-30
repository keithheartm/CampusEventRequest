
using System.ComponentModel.DataAnnotations;

namespace CampusEventRequest.Models
{
    public class RequestStatusHistory
    {
        public int RequestStatusHistoryId { get; set; }

        [Required]
        public int EventRequestId { get; set; }

        [Required]
        [StringLength(30)]
        public string PreviousStatus { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string NewStatus { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Remarks { get; set; }

        [Required]
        public string ChangedByUserId { get; set; } = string.Empty;

        public DateTime ChangedAt { get; set; } = DateTime.Now;

        // Navigation Properties
        public EventRequest? EventRequest { get; set; }

        public ApplicationUser? ChangedByUser { get; set; }
    }
}
