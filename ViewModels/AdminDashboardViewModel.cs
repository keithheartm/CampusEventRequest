
namespace CampusEventRequest.ViewModels
{
    public class AdminDashboardViewModel
    {
        // Dashboard Statistics
        public int TotalRequests { get; set; }

        public int PendingRequests { get; set; }

        public int ApprovedRequests { get; set; }

        public int RejectedRequests { get; set; }

        public int TotalStudents { get; set; }

        // Recent Event Requests
        public List<RecentEventRequestViewModel> RecentRequests
            { get; set; } = new();
    }

    public class RecentEventRequestViewModel
    {
        public int EventRequestId { get; set; }

        public string EventTitle { get; set; } = string.Empty;

        public string StudentName { get; set; } = string.Empty;

        public string CategoryName { get; set; } = string.Empty;

        public string VenueName { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public DateTime SubmittedAt { get; set; }
    }
}
