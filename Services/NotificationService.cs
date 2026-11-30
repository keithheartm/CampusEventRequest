
using CampusEventRequest.Data;
using CampusEventRequest.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace CampusEventRequest.Services
{
    public class NotificationService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<NotificationService> _logger;

        public NotificationService(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILogger<NotificationService> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        // ==========================================
        // NOTIFY ALL SAO PERSONNEL
        // ==========================================

        public async Task NotifySAOAsync(
            EventRequest request,
            string title,
            string message,
            string type = "Information")
        {
            ArgumentNullException.ThrowIfNull(request);

            var personnel = await _userManager
                .GetUsersInRoleAsync(RoleNames.SAOPersonnel);

            _logger.LogInformation(
                "Found {Count} SAO Personnel accounts.",
                personnel.Count);

            if (personnel.Count == 0)
            {
                _logger.LogWarning(
                    "No SAO Personnel accounts found. " +
                    "Check the assigned user roles.");

                return;
            }

            foreach (var user in personnel)
            {
                var notification = new Notification
                {
                    UserId = user.Id,

                    EventRequest = request,

                    Title = title,

                    Message = message,

                    Type = type,

                    IsRead = false,

                    CreatedAt = DateTime.Now
                };

                _context.Notifications.Add(notification);

                _logger.LogInformation(
                    "SAO notification prepared for user {UserId}.",
                    user.Id);
            }

            _logger.LogInformation(
                "{Count} SAO notifications prepared. " +
                "Awaiting database SaveChangesAsync.",
                personnel.Count);
        }

        // ==========================================
        // NOTIFY AN INDIVIDUAL STUDENT
        // ==========================================

        public void NotifyUser(
            string userId,
            int eventRequestId,
            string title,
            string message,
            string type = "Information")
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new ArgumentException(
                    "A valid notification recipient is required.",
                    nameof(userId));
            }

            if (eventRequestId <= 0)
            {
                throw new ArgumentException(
                    "A valid event request ID is required.",
                    nameof(eventRequestId));
            }

            var notification = new Notification
            {
                UserId = userId,

                EventRequestId = eventRequestId,

                Title = title,

                Message = message,

                Type = type,

                IsRead = false,

                CreatedAt = DateTime.Now
            };

            _context.Notifications.Add(notification);

            _logger.LogInformation(
                "Student notification prepared. " +
                "User: {UserId}, Request: {RequestId}, " +
                "Type: {NotificationType}.",
                userId,
                eventRequestId,
                type);
        }
    }
}
