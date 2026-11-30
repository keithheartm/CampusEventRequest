
using System.ComponentModel.DataAnnotations;

namespace CampusEventRequest.Models
{
    public class SystemSetting
    {
        public int SystemSettingId { get; set; }

        [Required]
        [StringLength(200)]
        [Display(Name = "Institution Name")]
        public string InstitutionName { get; set; }
            = "Divine Word College of Calapan, Inc.";

        [Required]
        [StringLength(150)]
        [Display(Name = "Office Name")]
        public string OfficeName { get; set; }
            = "Student Affairs Office";

        [Required]
        [StringLength(100)]
        [Display(Name = "System Name")]
        public string SystemName { get; set; }
            = "Campus Event Request";

        [Display(Name = "Accept Event Requests")]
        public bool AcceptEventRequests { get; set; } = true;

        [StringLength(500)]
        [Display(Name = "Submission Notice")]
        public string? SubmissionNotice { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
