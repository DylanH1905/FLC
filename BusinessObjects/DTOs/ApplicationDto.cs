using System.ComponentModel.DataAnnotations;
using BusinessObjects.Enums;

namespace BusinessObjects.DTOs;

public class ApplicationDto
{
    
}

public class JobSubmissionDto
{
    public int Id { get; set; }
    public int ApplicationId { get; set; }
    public string Summary { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public string? EmployerFeedback { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public List<JobSubmissionEvidenceDto> Evidences { get; set; } = new();
}

public class JobSubmissionEvidenceDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
}

public class RequestRevisionDto
{
    [Required(ErrorMessage = "Revision feedback is required.")]
    [StringLength(4000)]
    public string Feedback { get; set; } = string.Empty;
}

public class CreateApplicationDto
{
    [Required]
    public int JobId { get; set; }
    [Required(ErrorMessage = "Cover letter is required")]
    [StringLength(2000, ErrorMessage =  "Cover letter is too long")]
    public string CoverLetter { get; set; }
    public string? CvUrl { get; set; }
}

public class ApplicationHistoryDto
{
    public int Id { get; set; }
    public int JobId  { get; set; }
    public string JobTitle { get; set; }
    public decimal Budget { get; set; }
    public DateTime? Deadline  { get; set; }
    public string EmployerName  { get; set; }
    public string CompanyName   { get; set; }
    public string Logo { get; set; }
    public string CoverLetter { get; set; }
    public string? CvUrl { get; set; }
    public ApplicationStatus Status { get; set; }
    public DateTime AppliedAt  { get; set; }
    public JobSubmissionDto? Submission { get; set; }
}