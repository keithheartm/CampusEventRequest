
using System.ComponentModel.DataAnnotations;

namespace CampusEventRequest.Models
{
    public class EventRequest
    {
        public int EventRequestId { get; set; }

        // Event Information

        [Required]
        [StringLength(150)]
        public string EventTitle { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [StringLength(150)]
        public string OrganizationName { get; set; } = string.Empty;

        [StringLength(30)]
        public string ContactNumber { get; set; } = string.Empty;

        [Required]
        public DateTime EventStart { get; set; }

        [Required]
        public DateTime EventEnd { get; set; }

        [Range(1, 10000)]
        public int ExpectedAttendees { get; set; }

        [StringLength(500)]
        public string? SpecialRequirements { get; set; }

        // Foreign Keys

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public int EventCategoryId { get; set; }

        [Required]
        public int VenueId { get; set; }

        // Request Status

        [Required]
        [StringLength(30)]
        public string Status { get; set; } = "Pending";

        [StringLength(1000)]
        public string? AdminRemarks { get; set; }

        // Timestamps

        public DateTime SubmittedAt { get; set; } = DateTime.Now;

        public DateTime? UpdatedAt { get; set; }

        // Navigation Properties

        public ApplicationUser? User { get; set; }

        public EventCategory? EventCategory { get; set; }

        public Venue? Venue { get; set; }

        public ICollection<RequestStatusHistory> RequestStatusHistories
            { get; set; } = new List<RequestStatusHistory>();

        public ICollection<SupportingDocument> SupportingDocuments
            { get; set; } = new List<SupportingDocument>();
    }
}
