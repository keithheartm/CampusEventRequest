
namespace CampusEventRequest.ViewModels
{
    public class EventRequestListViewModel
    {
        public string? SearchTerm { get; set; }

        public string? StatusFilter { get; set; }

        public List<EventRequestListItemViewModel> Requests
            { get; set; } = new();
    }

    public class EventRequestListItemViewModel
    {
        public int EventRequestId { get; set; }

        public string EventTitle { get; set; } = string.Empty;

        public string StudentName { get; set; } = string.Empty;

        public string CategoryName { get; set; } = string.Empty;

        public string VenueName { get; set; } = string.Empty;

        public DateTime EventStart { get; set; }

        public DateTime SubmittedAt { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}
