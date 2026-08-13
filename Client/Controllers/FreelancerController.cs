using BusinessObjects.Common;
using BusinessObjects.DTOs;
using BusinessObjects.Enums;
using Client.Models.Auth;
using Client.Models.Freelancer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;

namespace Client.Controllers;

[Authorize(Roles = "FREELANCER")]
[Route("freelancer")]
public class FreelancerController : BaseController
{
    public FreelancerController(IHttpClientFactory factory) : base(factory)
    {
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard()
    {
        try
        {
            var data = await GetAsync<FreelancerDashboardViewModel>("api/freelancer/dashboard");
            return View(data);
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Cannot load dashboard: " + ex.Message;
            return View(new FreelancerDashboardViewModel());
        }
    }

    [HttpGet("personal-info")]
    public async Task<IActionResult> PersonalInfo()
    {
        try
        {
            var data = await GetAsync<FreelancerPersonalInfoDto>("api/freelancer/personal-info");
            var model = new FreelancerPersonalInfoViewModel { PersonalInfo = data };
            return View(model);
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Cannot load personal info: " + ex.Message;
            return RedirectToAction("Dashboard", "Freelancer");
        }
    }


    [HttpGet("personal-info/edit")]
    public async Task<IActionResult> EditPersonalInfo()
    {
        try
        {
            var data = await GetAsync<FreelancerPersonalInfoDto>("api/freelancer/personal-info");
            var model = new FreelancerPersonalInfoViewModel { PersonalInfo = data };
            return RedirectToAction("PersonalInfo", "Freelancer", model);
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction("PersonalInfo");
        }
    }

    [HttpPost("personal-info/edit")]
    public async Task<IActionResult> EditPersonalInfo(FreelancerPersonalInfoViewModel model)
    {
        try
        {
            if (model.ProfilePhoto != null && model.ProfilePhoto.Length > 0)
            {
                var successUpload =
                    await UploadFileAsync("api/freelancer/personal-info/avatar-upload", model.ProfilePhoto);
                if (!successUpload)
                {
                    TempData["Error"] = "Error uploading avatar";
                    return RedirectToAction("PersonalInfo");
                }
            }

            var updateDto = new UpdateFreelancerPersonalInfoDto
            {
                FullName = model.PersonalInfo.FullName,
                Email = model.PersonalInfo.Email,
                Phone = model.PersonalInfo.Phone,
                Address = model.PersonalInfo.Address
            };
            var success = await PutAsync("api/freelancer/personal-info", updateDto);
            if (success)
            {
                TempData["Success"] = "Cập nhật thông tin cá nhân thành công!";
                return RedirectToAction("PersonalInfo");
            }

            TempData["Error"] = "Cập nhật thông tin thất bại!";
            return RedirectToAction("PersonalInfo");
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction("PersonalInfo");
        }
    }

    [HttpGet("cv-portfolio")]
    public async Task<IActionResult> WorkProfile()
    {
        try
        {
            var data = await GetAsync<FreelancerCvDto>("api/freelancer/cv-portfolio");

            var skillsData = await GetAsync<PaginateResult<SkillDto>>("api/skills?page=1&pageSize=100");
            var allSkills = skillsData?.Items ?? new List<SkillDto>();

            var model = new FreelancerCvViewModel
            {
                CvPortfolio = data,
                AllSkills = allSkills,
                SelectedSkill = data.Skills?.Select(s => s.Id).ToList() ?? new List<int>()
            };
            return View(model);
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Không thể tải hồ sơ năng lực: " + ex.Message;
            return RedirectToAction("Dashboard");
        }
    }


    [HttpGet("cv-portfolio/edit")]
    public async Task<IActionResult> EditCvPortfolio()
    {
        try
        {
            var data = await GetAsync<FreelancerCvDto>("api/freelancer/cv-portfolio");
            var skillsData = await GetAsync<PaginateResult<SkillDto>>("api/skills?page=1&pageSize=100");
            var allSkills = skillsData?.Items ?? new List<SkillDto>();
            var model = new FreelancerCvViewModel
            {
                CvPortfolio = data,
                AllSkills = allSkills,
                SelectedSkill = data.Skills?.Select(s => s.Id).ToList() ?? new List<int>()
            };
            return RedirectToAction("WorkProfile");
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction("WorkProfile");
        }
    }

    [HttpPost("cv-portfolio/edit")]
    public async Task<IActionResult> EditCvPortfolio(FreelancerCvViewModel model)
    {
        try
        {
            if (model.CvFile != null && model.CvFile.Length > 0)
            {
                if (model.CvFile.Length > 5 * 1024 * 1024)
                {
                    TempData["Error"] = "Dung lượng file CV quá lớn (tối đa 5MB)";
                    return RedirectToAction("WorkProfile");
                }

                var extension = Path.GetExtension(model.CvFile.FileName).ToLower();
                var allowedExtensions = new[] { ".pdf", ".doc", ".docx" };
                if (!allowedExtensions.Contains(extension))
                {
                    TempData["Error"] = "Chỉ hỗ trợ file định dạng PDF, DOC, DOCX";
                    return RedirectToAction("WorkProfile");
                }

                var successUpload = await UploadFileAsync("api/freelancer/cv-portfolio/cv-upload", model.CvFile);
                if (!successUpload)
                {
                    TempData["Error"] = "Tải lên file CV thất bại";
                    return RedirectToAction("WorkProfile");
                }
            }

            var updateDto = new UpdateFreelancerCvDto
            {
                Title = model.CvPortfolio?.Title,
                Bio = model.CvPortfolio?.Bio,
                PortfolioUrl = model.CvPortfolio?.PortfolioUrl,
                PortfolioDescription = model.CvPortfolio?.PortfolioDescription,
                Skills = model.SelectedSkill ?? new List<int>()
            };
            var success = await PutAsync("api/freelancer/cv-portfolio", updateDto);
            if (success)
            {
                TempData["Success"] = "Cập nhật hồ sơ năng lực thành công!";
                return RedirectToAction("WorkProfile");
            }

            TempData["Error"] = "Cập nhật hồ sơ thất bại!";
            return RedirectToAction("WorkProfile");
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction("WorkProfile");
        }
    }

    [HttpGet("change-password")]
    public IActionResult ChangePassword()
    {
        return View(new ChangePasswordViewModel());
    }

    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);
        try
        {
            var success = await PutAsync("api/auth/change-password", new
            {
                OldPassword = model.OldPassword,
                NewPassword = model.NewPassword,
                ConfirmPassword = model.ConfirmPassword
            });

            if (success)
            {
                TempData["Success"] = "Đổi mật khẩu thành công!";
                return RedirectToAction("ChangePassword");
            }

            TempData["Error"] = "Đổi mật khẩu thất bại!";
            return RedirectToAction("ChangePassword");
        }
        catch (Exception e)
        {
            TempData["Error"] = e.Message;
            return RedirectToAction("ChangePassword");
        }
    }

    private static List<KeyValuePair<string, string>> BuildQueryParams(FreelancerFilterJobDto filter)
    {
        var q = new List<KeyValuePair<string, string>>();

        if (!string.IsNullOrWhiteSpace(filter.Keyword))
            q.Add(new("Keyword", filter.Keyword));           // ✅ bo "Filter."

        if (filter.CategoryId.HasValue)
            q.Add(new("CategoryId", filter.CategoryId.Value.ToString()));

        if (filter.MinBudget.HasValue)
            q.Add(new("MinBudget", filter.MinBudget.Value.ToString()));

        if (filter.MaxBudget.HasValue)
            q.Add(new("MaxBudget", filter.MaxBudget.Value.ToString()));

        if (filter.CreatedFrom.HasValue)
            q.Add(new("CreatedFrom", filter.CreatedFrom.Value.ToString("yyyy-MM-dd")));

        if (filter.CreatedTo.HasValue)
            q.Add(new("CreatedTo", filter.CreatedTo.Value.ToString("yyyy-MM-dd")));

        if (filter.DeadlineFrom.HasValue)
            q.Add(new("DeadlineFrom", filter.DeadlineFrom.Value.ToString("yyyy-MM-dd")));

        if (filter.DeadlineTo.HasValue)
            q.Add(new("DeadlineTo", filter.DeadlineTo.Value.ToString("yyyy-MM-dd")));

        foreach (var skillId in filter.SkillIds)
            q.Add(new("SkillIds", skillId.ToString()));      // ✅ bo "Filter."

        if (!string.IsNullOrWhiteSpace(filter.SortBy))
            q.Add(new("SortBy", filter.SortBy));

        q.Add(new("IsDescending", filter.IsDescending.ToString().ToLower()));
        q.Add(new("Page", (filter.Page < 1 ? 1 : filter.Page).ToString()));
        q.Add(new("PageSize", filter.PageSize.ToString()));

        return q;
    }

    [HttpGet("jobs")]
    public IActionResult JobList()
    {
        return RedirectToAction("Index", "Jobs");
    }

    [HttpGet("jobs/{id}")]
    public async Task<IActionResult> JobDetail(int id)
    {
        try
        {
            var job = await GetAsync<FreelancerJobDto>($"api/freelancer/jobs/{id}");
            if (job == null) return NotFound();

            var model = new FreelancerJobDetailViewModel
            {
                Job = job,
                ApplicationForm = new CreateApplicationDto { JobId = id }
            };
            return View(model);
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction("JobList");
        }
    }

    [HttpPost("jobs/apply")]
    public async Task<IActionResult> ApplyJob(FreelancerJobDetailViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
            TempData["Error"] = string.Join(" ", errors);
            return RedirectToAction("JobDetail", new { id = model.ApplicationForm.JobId });
        }

        try
        {
            //Xac thuc phia Client-side de upload CV
            if (model.CvFile != null && model.CvFile.Length > 0)
            {
                if (model.CvFile.Length > 5 * 1024 * 1024)
                {
                    TempData["Error"] = "Dung lượng file CV quá lớn (tối đa 5MB).";
                    return RedirectToAction("JobDetail", new { id = model.ApplicationForm.JobId });
                }

                var extension = Path.GetExtension(model.CvFile.FileName).ToLower();
                var allowedExtensions = new[] { ".pdf", ".doc", ".docx" };
                if (!allowedExtensions.Contains(extension))
                {
                    TempData["Error"] = "Chỉ hỗ trợ file định dạng PDF, DOC, DOCX.";
                    return RedirectToAction("JobDetail", new { id = model.ApplicationForm.JobId });
                }
            }

            var formFields = new Dictionary<string, string>
            {
                { "JobId", model.ApplicationForm.JobId.ToString() },
                { "CoverLetter", model.ApplicationForm.CoverLetter ?? "" }
            };

            var success = await PostMultipartFormAsync<bool>(
                "api/freelancer/jobs/apply",
                formFields,
                model.CvFile
            );

            if (success)
            {
                TempData["Success"] = "Nộp đơn ứng tuyển thành công!";
            }
            else
            {
                TempData["Error"] = "Nộp đơn ứng tuyển thất bại.";
            }
        }
        catch (Exception ex)
        {
            if (ex.Message.Contains("CoverLetter"))
            {
                TempData["Error"] = "Thư giới thiệu là bắt buộc và không vượt quá giới hạn.";
            }
            else
            {
                TempData["Error"] = "Đã xảy ra lỗi khi ứng tuyển. Vui lòng thử lại sau.";
            }
        }

        return RedirectToAction("JobDetail", new { id = model.ApplicationForm.JobId });
    }

    [HttpGet("applications")]
    public async Task<IActionResult> Applications([FromQuery] ApplicationStatus? status, [FromQuery] int page = 1)
    {
        try
        {
            int pageSize = 5;
            var queryParams = new List<KeyValuePair<string, string>>();
            if (status.HasValue)
            {
                queryParams.Add(new("status", ((int)status.Value).ToString()));
            }
            queryParams.Add(new("page", page.ToString()));
            queryParams.Add(new("pageSize", pageSize.ToString()));

            var url = QueryHelpers.AddQueryString("api/freelancer/applications", queryParams);
            var data = await GetAsync<PaginateResult<ApplicationHistoryDto>>(url);
            ViewData["StatusFilter"] = status;
            return View(data ?? new PaginateResult<ApplicationHistoryDto>());
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Cannot load application history: " + ex.Message;
            return RedirectToAction("Dashboard");
        }
    }

    [HttpPost("applications/{id}/cancel")]
    public async Task<IActionResult> CancelApplication(int id)
    {
        try
        {
            var success = await PutAsync($"api/freelancer/application/{id}/cancel", new { });
            if (success)
            {
                TempData["Success"] = "Application cancelled successfully!";
            }
            else
            {
                TempData["Error"] = "Failed to cancel application.";
            }
        }
        catch (Exception ex)
        {
            TempData["Error"] = "An error occurred: " + ex.Message;
        }
        return RedirectToAction("Applications");
    }

    [HttpGet("my-jobs")]
    public async Task<IActionResult> MyJobs()
    {
        try
        {
            var data = await GetAsync<List<MyJobDto>>("api/freelancer/my-jobs");
            return View(data ?? new List<MyJobDto>());
        }
        catch (Exception e)
        {
            TempData["Error"] = "Cannot load your jobs: "+e.Message;
            return View(new List<MyJobDto>());
        }
    }

    [HttpPost("reviews/create")]
    public async Task<IActionResult> CreateReview(CreateReviewDto dto)
    {
        try
        {
            var success = await PostAsync<CreateReviewDto, object>("api/reviews", dto);
            TempData["Success"] = "Danh gia nha tuyen dung thanh cong!";
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Dang danh gia that bai: " + ex.Message;
        }
        return RedirectToAction("MyJobs");
    }

    [HttpGet("transactions")]
    public async Task<IActionResult> Transactions(FilterTransactionDto filter, [FromQuery] int? page)
    {
        try
        {
            if (page.HasValue) filter.Page = page.Value;
            var query = new List<KeyValuePair<string, string>>
            {
                new("page", (filter.Page < 1 ? 1 : filter.Page).ToString()),
                new("pageSize", "10")
            };
            if (filter.Type.HasValue) query.Add(new("type", filter.Type.Value.ToString()));
            if (filter.FromDate.HasValue) query.Add(new("fromDate", filter.FromDate.Value.ToString("yyyy-MM-dd")));
            if (filter.ToDate.HasValue) query.Add(new("toDate", filter.ToDate.Value.ToString("yyyy-MM-dd")));

            var url = QueryHelpers.AddQueryString("api/wallet/transactions", query);
            var data = await GetAsync<PaginateResult<TransactionDto>>(url);
            var balanceData = await GetAsync<WalletBalanceDto>("api/wallet");

            ViewBag.Balance = balanceData?.Balance ?? 0;
            ViewBag.Filter = filter;
            return View(data ?? new PaginateResult<TransactionDto>());
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Cannot load transactions: " + ex.Message;
            return View(new PaginateResult<TransactionDto>());
        }
    }

    [HttpGet("statistical")]
    public async Task<IActionResult> Statistical()
    {
        try
        {
            var data = await GetAsync<FreelancerDashboardViewModel>("api/freelancer/dashboard");
            var transactions = await GetAsync<PaginateResult<TransactionDto>>("api/wallet/transactions?pageSize=50");
            ViewBag.Transactions = transactions?.Items ?? new List<TransactionDto>();
            return View(data ?? new FreelancerDashboardViewModel());
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Cannot load statistics: " + ex.Message;
            return View(new FreelancerDashboardViewModel());
        }
    }

    [HttpPost("report-employer")]
    public async Task<IActionResult> ReportEmployer([FromForm] int reportedUserId, [FromForm] string reason, [FromForm] string? description)
    {
        try
        {
            var dto = new CreateReportDto
            {
                ReportUserId = reportedUserId,
                Reason = reason,
                Description = description
            };

            var result = await PostAsync<CreateReportDto, ApiResult<bool>>("api/freelancer/report", dto);
            if (result != null && result.Success)
            {
                TempData["Success"] = result.Message ?? "Gửi báo cáo vi phạm thành công! Ban quản trị sẽ sớm xem xét.";
            }
            else
            {
                TempData["Error"] = result?.Message ?? "Gửi báo cáo vi phạm thất bại.";
            }
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Lỗi khi gửi báo cáo: " + ParseErrorMessage(ex.Message);
        }

        var referer = Request.Headers["Referer"].ToString();
        return Redirect(string.IsNullOrEmpty(referer) ? "/freelancer/jobs" : referer);
    }
}