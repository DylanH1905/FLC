using API.Helpers;
using API.Services.Auth;
using AutoMapper;
using BusinessObjects;
using BusinessObjects.DTOs;
using BusinessObjects.Enums;
using BusinessObjects.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace API.Controllers;

[Route("api/employer")]
[ApiController]
[Authorize(Roles = "EMPLOYER")]
public class EmployerController : BaseController
{
    public EmployerController(AppDbContext context, IMapper mapper, IUserService user) : base(context, mapper, user)
    {

    }

    [HttpGet("personal-info")]
    public async Task<IActionResult> GetPersonalInfo()
    {
        var userId = _user.UserId;
        var user = await _context.Users.Include(c => c.EmployerProfile)
            .FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null) return NotFound();
        if (user.EmployerProfile == null)
        {
            var newProfile = new EmployerProfile
            {
                AccountId = userId,
                CompanyName = "New Company",
                Description = "New Description",
            };
            _context.EmployerProfiles.Add(newProfile);
            await _context.SaveChangesAsync();
        }

        var dto = new EmployerDto
        {
            AccountId = user.Id,
            FullName = user.FullName,
            CompanyName = user.EmployerProfile?.CompanyName ?? "",
            Description = user.EmployerProfile?.Description ?? "",
            Email = user.Email,
            Phone = user.EmployerProfile?.Phone,
            Address = user.EmployerProfile?.Address,
            Logo = user.EmployerProfile?.Logo ?? ""
        };
        return Ok(dto);
    }

    [HttpGet("freelancer-profile/{id}")]
    public async Task<IActionResult> GetFreelancerProfile(int id)
    {
        var profile = await _context.FreelancerProfiles
            .Include(p => p.Account)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (profile == null)
            return NotFound("Freelancer profile not found");

        var dto = new FreelancerCvDto
        {
            ProfileId = profile.Id,
            AccountId = profile.AccountId,
            FullName = profile.Account?.FullName,
            ProfilePhoto = profile.ProfilePhoto,
            Title = profile.Title,
            Bio = profile.Bio,
            CVUrl = profile.CVUrl,
            PortfolioUrl = profile.PortfolioUrl,
            PortfolioDescription = profile.PortfolioDescription
        };

        var skillIds = await _context.FreelancerSkills
            .Where(fs => fs.FreelancerProfileId == profile.Id)
            .Select(fs => fs.SkillId)
            .ToListAsync();

        var skills = await _context.Skills
            .Where(s => skillIds.Contains(s.Id))
            .ToListAsync();

        dto.Skills = _mapper.Map<List<SkillDto>>(skills);

        return Ok(dto);
    }

    [HttpPut("personal-info")]
    public async Task<IActionResult> UpdateEmployerProfile([FromBody] UpdateEmployerProfileDto dto)
    {
        var userId = _user.UserId;
        var user = await _context.Users.Include(c => c.EmployerProfile)
            .FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null) return NotFound(new { message = "User not found" });

        var isEmailExist = await _context.Users.AnyAsync(e => e.Email == dto.Email && e.Id != userId);
        if (isEmailExist) return BadRequest(new { message = "Email already in use" });

        if (!string.IsNullOrEmpty(dto.Phone))
        {
            if (dto.Phone.Length > 12)
                return BadRequest(new { message = "Phone number is too long (max 12 characters)" });
            var isPhoneExist = await _context.EmployerProfiles
                .AnyAsync(e => e.Phone == dto.Phone && e.AccountId != userId);
            if (isPhoneExist)
                return BadRequest(new { message = "Phone number already in use" });
        }

        user.FullName = dto.FullName ?? user.FullName;
        user.Email = dto.Email;

        if (user.EmployerProfile != null)
        {
            user.EmployerProfile.CompanyName = dto.CompanyName;
            user.EmployerProfile.Description = dto.Description;
            user.EmployerProfile.Phone = dto.Phone;
            user.EmployerProfile.Address = dto.Address;
        }

        await _context.SaveChangesAsync();
        return Ok(new { message = "Updated personal info successfully" });
    }

    [HttpPost("personal-info/logo-upload")]
    public async Task<IActionResult> UploadLogo(IFormFile file)
    {
        var profile = await _context.EmployerProfiles.FirstOrDefaultAsync(p => p.AccountId == _user.UserId);
        if (profile == null) return NotFound();

        if (!FileValidateHelper.IsAvatarValid(file)) return BadRequest();
        if (file.Length > 0)
        {
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "logo");
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }
            var path = Path.Combine(folderPath, file.FileName);
            using (var stream = System.IO.File.Create(path))
            {
                await file.CopyToAsync(stream);
            }
            var request = HttpContext.Request;
            profile.Logo = $"{request.Scheme}://{request.Host}/uploads/logo/" + file.FileName;
        }
        else
        {
            profile.Logo = "";
        }
        await _context.SaveChangesAsync();
        return Ok(new { message = "Logo upload successfully" });
    }




    // GET: api/employer/applications
    [HttpGet("applications")]
    public async Task<IActionResult> GetApplications()
    {
        var userId = _user.UserId;

        // Lay thong tin Profile Employer cua User hien tai
        var employer = await _context.EmployerProfiles
            .FirstOrDefaultAsync(e => e.AccountId == userId);

        if (employer == null)
            return BadRequest(new { message = "Employer profile not found." });

        // Truy van tat ca application gui den Job cua Employer nay
        var applications = await _context.Applications
            .Include(a => a.Job)
            .Include(a => a.FreelancerProfile)
                .ThenInclude(f => f.Account)
            .Include(a => a.JobSubmission)
            .ThenInclude(s => s.Evidences)
            .Where(a => a.Job.EmployerProfileId == employer.Id)
            .OrderByDescending(a => a.AppliedAt)
            .ToListAsync();

        var reviewedFreelancerIds = await _context.Reviews
            .Where(r => r.ReviewerId == userId)
            .Select(r => r.RevieweeId)
            .ToListAsync();
        var reviewedSet = reviewedFreelancerIds.ToHashSet();

        var applicationDtos = _mapper.Map<List<EmployerApplicationDto>>(applications);
        foreach (var applicationDto in applicationDtos)
        {
            applicationDto.IsReviewed = reviewedSet.Contains(applicationDto.FreelancerAccountId);
        }

        return Ok(applicationDtos);
    }

    [HttpPut("applications/{id}/status")]
    public async Task<IActionResult> UpdateApplicationStatus(int id, [FromQuery] ApplicationStatus status)
    {
        var userId = _user.UserId;

        if (status != ApplicationStatus.ACCEPTED && status != ApplicationStatus.REJECTED)
        {
            return BadRequest(new { message = "Invalid application status." });
        }

        // Tim Application va Employer
        var application = await _context.Applications
            .Include(a => a.Job)
            .Include(a => a.FreelancerProfile)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (application == null)
            return NotFound(new { message = "The application does not exist." });

        // Xac thuc Job co phai cua Employer dang login khong
        var employer = await _context.EmployerProfiles.FirstOrDefaultAsync(e => e.AccountId == userId);
        if (employer == null || application.Job.EmployerProfileId != employer.Id)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "You do not have permission to approve this application." });
        }

        // Update trang thai
        if (status == ApplicationStatus.ACCEPTED)
        {
            application.Status = ApplicationStatus.IN_PROGRESS;
            application.Job.Status = JobStatus.IN_PROGRESS;

            // Notify accepted Freelancer
            _context.Notifications.Add(new Notification
            {
                AccountId = application.FreelancerProfile.AccountId,
                Content = $"Your application for the job \"{application.Job.Title}\" has been accepted!"
            });

            // Reject other pending applications for this job
            var otherPending = await _context.Applications
                .Include(a => a.FreelancerProfile)
                .Where(a => a.JobId == application.JobId
                         && a.Id != application.Id
                         && a.Status == ApplicationStatus.PENDING)
                .ToListAsync();

            foreach (var other in otherPending)
            {
                other.Status = ApplicationStatus.REJECTED;
                _context.Notifications.Add(new Notification
                {
                    AccountId = other.FreelancerProfile.AccountId,
                    Content = $"Your application for the job \"{application.Job.Title}\" has been rejected."
                });
            }
        }
        else
        {
            application.Status = status;
            _context.Notifications.Add(new Notification
            {
                AccountId = application.FreelancerProfile.AccountId,
                Content = $"Your application for the job \"{application.Job.Title}\" has been rejected."
            });
        }

        _context.Applications.Update(application);


        await _context.SaveChangesAsync();

        return Ok(new { message = $"The application status has been updated to: {application.Status}" });
    }


    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard()
    {
        var userId = _user.UserId;

        var profile = await _context.EmployerProfiles
            .FirstOrDefaultAsync(e => e.AccountId == userId);

        if (profile == null)
            return BadRequest("Employer not found");

        var jobsQuery = _context.Jobs
            .Where(j => j.EmployerProfileId == profile.Id);

        var totalJobs = await jobsQuery.CountAsync();

        var activeJobs = await jobsQuery.CountAsync(j =>
            j.Status == JobStatus.ACTIVE);

        var jobIds = await jobsQuery
            .Select(j => j.Id)
            .ToListAsync();

        var applicationsQuery = _context.Applications
            .Include(a => a.Job)
            .Include(a => a.FreelancerProfile)
                .ThenInclude(f => f.Account)
            .Where(a => a.Job.EmployerProfileId == profile.Id);

        var totalApplications = await applicationsQuery.CountAsync();

        var pendingApplications = await applicationsQuery.CountAsync(a =>
            a.Status == ApplicationStatus.PENDING);

        var recentJobs = await jobsQuery
            .Include(j => j.JobSkills)
                .ThenInclude(js => js.Skill)
            .Include(j => j.Applications)
            .OrderByDescending(j => j.CreatedAt)
            .Take(5)
            .ToListAsync();

        var recentApplications = await applicationsQuery
            .OrderByDescending(a => a.AppliedAt)
            .Take(5)
            .ToListAsync();

        var dto = new EmployerDashboardDto
        {
            TotalJobs = totalJobs,

            ActiveJobs = activeJobs,

            TotalApplications = totalApplications,

            PendingApplications = pendingApplications,

            RecentJobs = recentJobs.Select(j => new EmployerRecentJobDto
            {
                Id = j.Id,
                Title = j.Title,
                Deadline = j.Deadline,
                ApplicationCount = j.Applications.Count,
                IsActive = j.Status == JobStatus.ACTIVE,
                Skills = j.JobSkills
                    .Select(x => x.Skill.Name)
                    .ToList()
            }).ToList(),

            RecentApplications = recentApplications.Select(a => new EmployerRecentApplicationDto
            {
                Id = a.Id,
                JobId = a.JobId,
                FreelancerProfileId = a.FreelancerProfileId,
                JobTitle = a.Job.Title,
                CandidateName = a.FreelancerProfile.Account.FullName,
                CandidateAvatar = a.FreelancerProfile?.ProfilePhoto ?? "",
                AppliedAt = a.AppliedAt,
                Status = a.Status
            }).ToList()
        };

        return Ok(dto);
    }

    /// <summary>
    /// Employer xac nhan hoan thanh Job → Thanh toan tu dong
    /// </summary>
    [HttpPost("applications/{id}/complete")]
    public async Task<IActionResult> CompleteApplication(int id)
    {
        var userId = _user.UserId;
        var feeSettings = HttpContext.RequestServices
            .GetRequiredService<Microsoft.Extensions.Options.IOptions<BusinessObjects.Common.ServiceFeeSettings>>().Value;

        var application = await _context.Applications
            .Include(a => a.Job)
            .Include(a => a.FreelancerProfile)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (application == null)
            return NotFound("Application not found");

        // Verify ownership
        var employer = await _context.EmployerProfiles
            .FirstOrDefaultAsync(e => e.AccountId == userId);
        if (employer == null || application.Job.EmployerProfileId != employer.Id)
            return Forbid();

        // Verify status
        if (application.Status != ApplicationStatus.WAITING_FOR_REVIEW)
            return BadRequest("Only submitted applications awaiting review can be completed.");

        var budget = application.Job.Budget;
        var commission = budget * feeSettings.CommissionPercent / 100;
        var freelancerReceives = budget - commission;

        var employerWallet = await _context.Wallets
            .FirstOrDefaultAsync(w => w.UserId == userId);

        if (employerWallet == null)
        {
            employerWallet = new Wallet
            {
                UserId = userId,
                Balance = 0,
                UpdatedAt = DateTime.Now
            };
            _context.Wallets.Add(employerWallet);
            await _context.SaveChangesAsync();
        }

        if (employerWallet.Balance < budget)
        {
            return BadRequest(new
            {
                message = $"Employer wallet balance is insufficient to complete this job. Required: {budget:N0} VND. Please top up your wallet first."
            });
        }

        var freelancerWallet = await _context.Wallets
            .FirstOrDefaultAsync(w => w.UserId == application.FreelancerProfile.AccountId);

        if (freelancerWallet == null)
        {
            freelancerWallet = new Wallet
            {
                UserId = application.FreelancerProfile.AccountId,
                Balance = 0,
                UpdatedAt = DateTime.Now
            };
            _context.Wallets.Add(freelancerWallet);
            await _context.SaveChangesAsync();
        }

        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var paymentReference = $"JOB-{application.JobId}-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}";

            employerWallet.Balance -= budget;
            employerWallet.UpdatedAt = DateTime.Now;
            _context.Transactions.Add(new Transaction
            {
                WalletId = employerWallet.Id,
                JobId = application.JobId,
                Type = TransactionType.JOB_PAYMENT,
                TransactionCode = $"{paymentReference}-PAYMENT",
                Amount = -budget,
                BalanceAfter = employerWallet.Balance,
                Description = $"Payment for Job: {application.Job.Title}"
            });

            freelancerWallet.Balance += freelancerReceives;
            freelancerWallet.UpdatedAt = DateTime.Now;
            _context.Transactions.Add(new Transaction
            {
                WalletId = freelancerWallet.Id,
                JobId = application.JobId,
                Type = TransactionType.JOB_EARNING,
                TransactionCode = $"{paymentReference}-EARNING",
                Amount = freelancerReceives,
                BalanceAfter = freelancerWallet.Balance,
                Description = application.Job.Title
            });

            freelancerWallet.Balance -= commission;
            freelancerWallet.UpdatedAt = DateTime.Now;
            _context.Transactions.Add(new Transaction
            {
                WalletId = freelancerWallet.Id,
                JobId = application.JobId,
                Type = TransactionType.COMMISSION_FEE,
                TransactionCode = $"{paymentReference}-COMMISSION",
                Amount = -commission,
                BalanceAfter = freelancerWallet.Balance,
                Description = $"Commission fee {feeSettings.CommissionPercent}%: {application.Job.Title}"
            });

            application.Status = ApplicationStatus.COMPLETED;
            application.Job.Status = JobStatus.COMPLETED;

            _context.Notifications.Add(new Notification
            {
                AccountId = application.FreelancerProfile.AccountId,
                Content = $"Job \"{application.Job.Title}\" has been completed! You received +{freelancerReceives:N0} VND (after {feeSettings.CommissionPercent}% fee)."
            });

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return Ok(new
            {
                message = "Job completed & payment processed!",
                budget,
                commission,
                freelancerReceives
            });
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    [HttpPost("applications/{id}/request-revision")]
    public async Task<IActionResult> RequestRevision(int id, [FromBody] RequestRevisionDto dto)
    {
        var employer = await _context.EmployerProfiles.FirstOrDefaultAsync(e => e.AccountId == _user.UserId);
        if (employer == null) return Forbid();

        var application = await _context.Applications
            .Include(a => a.Job)
            .Include(a => a.FreelancerProfile)
            .Include(a => a.JobSubmission)
            .FirstOrDefaultAsync(a => a.Id == id && a.Job.EmployerProfileId == employer.Id);

        if (application == null) return NotFound("Application not found.");
        if (application.Status != ApplicationStatus.WAITING_FOR_REVIEW || application.JobSubmission == null)
            return BadRequest("Only a submitted job can be returned for revision.");

        application.Status = ApplicationStatus.IN_PROGRESS;
        application.JobSubmission.EmployerFeedback = dto.Feedback.Trim();
        _context.Notifications.Add(new Notification
        {
            AccountId = application.FreelancerProfile.AccountId,
            Content = $"Your submission for \"{application.Job.Title}\" needs revision: {application.JobSubmission.EmployerFeedback}",
            IsRead = false,
            CreatedAt = DateTime.Now
        });

        await _context.SaveChangesAsync();
        return Ok(new { message = "Revision request sent to the freelancer." });
    }

    [HttpPost("report")]
    public async Task<IActionResult> CreateReport([FromBody] CreateReportDto dto)
    {
        var reporterId = _user.UserId;
        var targetUserId = dto.ReportUserId;

        var fre = await _context.FreelancerProfiles.FirstOrDefaultAsync(f => f.Id == targetUserId);
        if (fre != null)
        {
            targetUserId = fre.AccountId;
        }
        else
        {
            var emp = await _context.EmployerProfiles.FirstOrDefaultAsync(e => e.Id == targetUserId);
            if (emp != null)
            {
                targetUserId = emp.AccountId;
            }
        }

        var report = new Report
        {
            ReporterId = reporterId,
            ReportedUserId = targetUserId,
            Reason = dto.Reason,
            Description = dto.Description,
            Status = ReportStatus.PENDING,
            CreatedAt = DateTime.UtcNow
        };

        _context.Reports.Add(report);
        await _context.SaveChangesAsync();

        return Ok(new { message = "The report has been successfully submitted. The administration will review it shortly." });
    }
}