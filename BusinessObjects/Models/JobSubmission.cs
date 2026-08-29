using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessObjects.Models
{
    public class JobSubmission
    {
        [Key]
        public int Id { get; set; }

        public int ApplicationId { get; set; }

        [Required]
        [MaxLength(2000)]
        public string Summary { get; set; } = string.Empty;

        [MaxLength(4000)]
        public string? Notes { get; set; }

        [MaxLength(4000)]
        public string? EmployerFeedback { get; set; }

        public DateTime? SubmittedAt { get; set; }

        [ForeignKey(nameof(ApplicationId))]
        public Application Application { get; set; } = null!;

        public ICollection<JobSubmissionEvidence> Evidences { get; set; } = new List<JobSubmissionEvidence>();
    }
}