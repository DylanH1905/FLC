using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessObjects.Models
{
    public class JobSubmissionEvidence
    {
        [Key]
        public int Id { get; set; }

        public int JobSubmissionId { get; set; }

        [Required]
        [MaxLength(255)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(2000)]
        public string Url { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Type { get; set; } = string.Empty;

        [ForeignKey(nameof(JobSubmissionId))]
        public JobSubmission JobSubmission { get; set; } = null!;
    }
}