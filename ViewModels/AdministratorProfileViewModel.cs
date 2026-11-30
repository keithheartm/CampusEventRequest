
using System.ComponentModel.DataAnnotations;

namespace CampusEventRequest.ViewModels
{
    public class AdministratorProfileViewModel
    {
        [Required]
        [StringLength(100)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = "";

        [Required]
        [StringLength(100)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = "";

        [EmailAddress]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = "";
    }
}
