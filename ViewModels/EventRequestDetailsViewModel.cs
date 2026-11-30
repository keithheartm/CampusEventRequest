
using System.ComponentModel.DataAnnotations;

namespace CampusEventRequest.ViewModels
{
    public class EventRequestDetailsViewModel
    {
        public int EventRequestId { get; set; }

        public string EventTitle { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime EventStart { get; set; }

        public DateTime EventEnd { get; set; }

        public int ExpectedAttendees { get; set; }

        public string? SpecialRequirements { get; set; }

        public string StudentName { get; set; } = string.Empty;

        public string StudentEmail { get; set; } = string.Empty;

        public string CategoryName { get; set; } = string.Empty;

        public string VenueName { get; set; } = string.Empty;

        public int VenueCapacity { get; set; }

        public string Status { get; set; } = string.Empty;

        public string? AdminRemarks { get; set; }

        public DateTime SubmittedAt { get; set; }

        public List<RequestHistoryItemViewModel> History { get; set; }
            = new();
    }

    public class RequestHistoryItemViewModel
    {
        public string PreviousStatus { get; set; } = string.Empty;

        public string NewStatus { get; set; } = string.Empty;

        public string? Remarks { get; set; }

        public string ChangedBy { get; set; } = string.Empty;

        public DateTime ChangedAt { get; set; }
    }

    public class UpdateRequestStatusViewModel
    {
        public int EventRequestId { get; set; }

        [Required]
        public string Status { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? AdminRemarks { get; set; }
    }
}
