
using System.ComponentModel.DataAnnotations;

namespace CampusEventRequest.Models
{
    public class SupportingDocument
    {
        public int SupportingDocumentId { get; set; }

        public int EventRequestId { get; set; }

        [Required]
        public string UploadedByUserId { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string OriginalFileName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string ContentType { get; set; } = "application/pdf";

        public long FileSize { get; set; }

        [Required]
        [System.ComponentModel.DataAnnotations.Schema.Column(
            TypeName = "longblob")]
        public byte[] FileContent { get; set; } = Array.Empty<byte>();

        public DateTime UploadedAt { get; set; } = DateTime.Now;

        // Navigation Properties

        public EventRequest? EventRequest { get; set; }

        public ApplicationUser? UploadedByUser { get; set; }
    }
}
