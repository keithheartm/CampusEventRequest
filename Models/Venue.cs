
using System.ComponentModel.DataAnnotations;

namespace CampusEventRequest.Models
{
    public class Venue
    {
        public int VenueId { get; set; }

        [Required]
        [StringLength(100)]
        public string VenueName { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Description { get; set; }

        [Range(1, 100000,
            ErrorMessage = "Capacity must be between 1 and 100,000.")]
        public int Capacity { get; set; }

        public bool IsAvailable { get; set; } = true;
    }
}
