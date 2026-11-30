using System.ComponentModel.DataAnnotations;

namespace CampusEventRequest.Models
{
    public class EventCategory
    {
        public int EventCategoryId { get; set; }

        [Required]
        [StringLength(100)]
        public string CategoryName { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
    }
}