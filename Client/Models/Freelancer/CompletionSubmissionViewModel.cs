using BusinessObjects.DTOs;
using System.ComponentModel.DataAnnotations;

namespace Client.Models.Freelancer;

public class CompletionSubmissionViewModel
{
    public MyJobDto Job { get; set; } = new();
    public JobSubmissionDto Submission { get; set; } = new();

    [Required(ErrorMessage = "Please describe the completed work.")]
    [StringLength(2000)]
    public string Summary { get; set; } = string.Empty;

    [StringLength(4000)]
    public string? Notes { get; set; }

    public string? EvidenceUrls { get; set; }
    public List<IFormFile> EvidenceFiles { get; set; } = new();
}