
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace CampusEventRequest.ViewModels
{
    public class StudentRequestViewModel
    {
        public int EventRequestId { get; set; }

        [Required]
        [StringLength(150)]
        [Display(Name = "Event Title")]
        public string EventTitle { get; set; } = "";

        [Required]
        [StringLength(1000)]
        [Display(Name = "Event Description")]
        public string Description { get; set; } = "";

        [Required(ErrorMessage = "Please enter your organization name.")]
        [StringLength(150)]
        [Display(Name = "Organization Name")]
        public string OrganizationName { get; set; } = "";

        [Required(ErrorMessage = "Please enter your contact number.")]
        [RegularExpression(
            @"^(\+639|09)\d{9}$",
            ErrorMessage = "Enter a valid Philippine mobile number.")]
        [Display(Name = "Contact Number")]
        public string ContactNumber { get; set; } = "";

        [Range(1, int.MaxValue,
            ErrorMessage = "Please select an event category.")]
        [Display(Name = "Event Category")]
        public int EventCategoryId { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Please select a venue.")]
        [Display(Name = "Proposed Venue")]
        public int VenueId { get; set; }

        [Required]
        [Display(Name = "Start Date and Time")]
        public DateTime EventStart { get; set; }
            = DateTime.Today.AddDays(1).AddHours(8);

        [Required]
        [Display(Name = "End Date and Time")]
        public DateTime EventEnd { get; set; }
            = DateTime.Today.AddDays(1).AddHours(12);

        [Range(1, 10000)]
        [Display(Name = "Expected Attendees")]
        public int ExpectedAttendees { get; set; } = 1;

        [StringLength(500)]
        [Display(Name = "Special Requirements")]
        public string? SpecialRequirements { get; set; }

        [Display(Name = "Supporting Documents")]
        public List<IFormFile> Documents { get; set; } = new();
    }
}
