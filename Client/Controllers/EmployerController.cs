using BusinessObjects.Common;
using BusinessObjects.DTOs;
using Client.Models.Employer;
using Client.Models.Jobs;
using Client.Models.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.WebUtilities;
using BusinessObjects.Enums;

namespace Client.Controllers;

[Authorize(Roles = "EMPLOYER")]
[Route("employer")]
public class EmployerController : BaseController
{
    public EmployerController(IHttpClientFactory factory) : base(factory)
    {
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard()
    {
        try
        {
            var data = await GetAsync<EmployerDashboardViewModel>("api/employer/dashboard");
            return View(data);
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Cannot load dashboard: " + ex.Message;
            return View(new EmployerDashboardViewModel());
        }
    }

    [HttpGet("personal-info")]
    public async Task<IActionResult> PersonalInfo()
    {
        try
        {
            var data = await GetAsync<EmployerDto>("api/employer/personal-info");
            var model = new EmployerPersonalInfoViewModel
            {
                Employer = data,
            };
            return View(model);
        }
        catch (Exception e)
        {
            TempData["Error"] = "Cannot load personal info: " + e.Message;
            return RedirectToAction("PersonalInfo", "Employer");
        }
    }

    [HttpGet("personal-info/edit")]
    public async Task<IActionResult> PersonalInfoEdit()
    {
        try
        {
            var data = await GetAsync<EmployerDto>("api/employer/personal-info");
            var model = new EmployerPersonalInfoViewModel
            {
                Employer = data
            };
            return View(model);
        }
        catch (Exception e)
        {
            TempData["Error"] = e.Message;
            return RedirectToAction("PersonalInfo", "Employer");
        }
    }

    [HttpPost("personal-info/edit")]
    public async Task<IActionResult> PersonalInfoEdit(EmployerPersonalInfoViewModel model)
    {
        try
        {
            if (model.LogoImg != null && model.LogoImg.Length > 0)
            {
                var successUpload = await UploadFileAsync("api/employer/personal-info/logo-upload", model.LogoImg);
                if (!successUpload)
                {
                    TempData["Error"] = "Cannot upload logo file";
                    return RedirectToAction("PersonalInfo", "Employer");
                }
            }
            var dto = new UpdateEmployerProfileDto
            {
                FullName = model.Employer.FullName,
                CompanyName = model.Employer.CompanyName,
                Description = model.Employer.Description,
                Email = model.Employer.Email,
                Phone = model.Employer.Phone,
                Address = model.Employer.Address,
            };

            var success = await PutAsync("api/employer/personal-info", dto);
            if (success)
            {
                TempData["Success"] = "Profile updated successfully!";
                return RedirectToAction("PersonalInfo", "Employer");
            }

            TempData["Error"] = "Failed to update profile!";
            return RedirectToAction("PersonalInfo", "Employer");
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction("PersonalInfo", "Employer");
        }
    }


    // GET: /employer/applications
    [HttpGet("applications")]
    public async Task<IActionResult> Applications()
    {
        try
        {
            // Goi API lay ds don Apply
            var list = await GetAsync<List<EmployerApplicationDto>>("api/employer/applications");
            return View(list ?? new List<EmployerApplicationDto>());
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Cannot load application list: " + ex.Message;
            return View(new List<EmployerApplicationDto>());
        }
    }

    // POST: /employer/applications/approve
    [HttpPost("applications/approve")]
    public async Task<IActionResult> Approve(int id, string status)
    {
        try
        {
            // Goi api cap nhat trang thai ung tuyen
            // status truyen len: ACCEPTED = 2 hoac REJECTED = 3
            var url = $"api/employer/applications/{id}/status?status={status}";
            var success = await PutAsync<object>(url, new { });

            if (success)
            {
                TempData["Success"] = status == "2" ? "Application approved successfully!" : "Application rejected.";
            }
            else
            {
                TempData["Error"] = "Failed to update application status.";
            }
        }
        catch (Exception ex)
        {
            TempData["Error"] = "An error occurred: " + ex.Message;
        }
        return RedirectToAction("Applications");
    }

    // POST: /employer/applications/complete
    [HttpPost("applications/complete")]
    public async Task<IActionResult> Complete(int id)
    {
        try
        {
            var success = await PostAsync<object, object>($"api/employer/applications/{id}/complete", new { });
            TempData["Success"] = "Job completion and payment confirmed successfully!";
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Payment failed: " + ex.Message;
        }
        return RedirectToAction("Applications");
    }

    [HttpPost("applications/request-revision")]
    public async Task<IActionResult> RequestRevision(int id, string feedback)
    {
        try
        {
            await PostAsync<RequestRevisionDto, object>($"api/employer/applications/{id}/request-revision",
                new RequestRevisionDto { Feedback = feedback });
            TempData["Success"] = "Revision request sent to the freelancer.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Could not send revision request: " + ex.Message;
        }

        return RedirectToAction("Applications");
    }


    [HttpGet("jobs/create")]
    public async Task<IActionResult> CreateJob()
    {
        try
        {
            var vm = new CreateJobViewModel
            {
                Deadline = DateTime.Today.AddDays(7),
                Categories = await GetAsync<List<CategoryDto>>("api/categories"),
                Skills = await GetAsync<List<SkillDto>>("api/skills/all"),
                ApplicationsCount = 0
            };

            return View("JobForm", vm);
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(MyJobs));
        }
    }

    [HttpPost("jobs/create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateJob(CreateJobViewModel model, string submitAction)
    {
        if (!ModelState.IsValid)
        {
            model.Categories = await GetAsync<List<CategoryDto>>("api/categories");
            model.Skills = await GetAsync<List<SkillDto>>("api/skills/all");

            return View("JobForm", model);
        }

        try
        {
            if (model.AttachedImages != null && model.AttachedImages.Any())
            {
                var validImages = model.AttachedImages.Where(img => img.Length > 0).ToList();
                if (validImages.Count > 3)
                {
                    ModelState.AddModelError(string.Empty, "You can only attach up to 3 images!");
                    model.Categories = await GetAsync<List<CategoryDto>>("api/categories");
                    model.Skills = await GetAsync<List<SkillDto>>("api/skills/all");
                    return View("JobForm", model);
                }

                var imageUrls = new List<string>();
                foreach (var imgFile in validImages)
                {
                    var imgUrl = await UploadJobImageAsync("api/jobs/upload-image", imgFile);
                    if (!string.IsNullOrEmpty(imgUrl))
                    {
                        imageUrls.Add(imgUrl);
                    }
                }

                if (imageUrls.Any())
                {
                    var attachmentsHtml = "<div class='job-attachments mt-4'><h6 class='fw-bold text-dark mb-2'><i class='bi bi-paperclip'></i> Anh dinh kem:</h6><div class='d-flex gap-2 flex-wrap'>";
                    foreach (var url in imageUrls)
                    {
                        attachmentsHtml += $"<a href='{url}' target='_blank'><img src='{url}' style='max-height: 150px; border-radius: 8px; border: 1px solid #dee2e6;' /></a>";
                    }
                    attachmentsHtml += "</div></div>";
                    model.Description += attachmentsHtml;
                }
            }

            int? categoryId = null;
            string? newCategoryName = null;
            if (int.TryParse(model.CategoryId, out int catId))
            {
                categoryId = catId;
            }
            else if (!string.IsNullOrWhiteSpace(model.CategoryId))
            {
                newCategoryName = model.CategoryId;
            }

            var skills = new List<int>();
            var newSkills = new List<string>();
            if (model.SkillIds != null)
            {
                foreach (var s in model.SkillIds)
                {
                    if (int.TryParse(s, out int skId))
                    {
                        skills.Add(skId);
                    }
                    else if (!string.IsNullOrWhiteSpace(s))
                    {
                        newSkills.Add(s);
                    }
                }
            }

            var dto = new CreateJobDto
            {
                Title = model.Title,
                Description = model.Description,
                Budget = model.Budget,
                CategoryId = categoryId,
                NewCategoryName = newCategoryName,
                Deadline = model.Deadline,
                Skills = skills,
                NewSkills = newSkills,
                IsDraft = submitAction == "draft"
            };

            await PostAsync<CreateJobDto, JobDto>("api/jobs", dto);
            TempData["Success"] = submitAction == "draft"
                ? "Draft saved successfully."
                : "Job posted successfully!";
            return RedirectToAction(nameof(MyJobs));
        }
        catch (Exception ex)
        {
            string errorMessage = ex.Message;
            try
            {
                using (var doc = System.Text.Json.JsonDocument.Parse(ex.Message))
                {
                    if (doc.RootElement.TryGetProperty("message", out var msgProp))
                    {
                        errorMessage = msgProp.GetString() ?? ex.Message;
                    }
                }
            }
            catch
            {
                // Ignore JSON parsing errors
            }

            ModelState.AddModelError(string.Empty, errorMessage);
            model.Categories = await GetAsync<List<CategoryDto>>("api/categories");
            model.Skills = await GetAsync<List<SkillDto>>("api/skills/all");
            return View("JobForm", model);
        }
    }

    [HttpGet("jobs")]
    public async Task<IActionResult> MyJobs(FilterJobDto filter, [FromQuery] int? page)
    {
        try
        {
            // override page from query
            if (page.HasValue)
            {
                filter.Page = page.Value;
            }

            filter.Page = filter.Page <= 0 ? 1 : filter.Page;

            // build query string
            var queries = BuildQueryParams(filter);

            var url = QueryHelpers.AddQueryString("api/jobs", queries);

            // parallel calls (FAST UI)
            var jobsTask = GetAsync<PaginateResult<JobDto>>(url);
            var skillsTask = GetAsync<List<SkillDto>>("api/skills/all");

            await Task.WhenAll(jobsTask, skillsTask);

            var jobs = jobsTask.Result;
            var skills = skillsTask.Result;

            ViewBag.Skills = new SelectList(skills, "Id", "Name");

            return View(new ListJobsViewModel
            {
                Filter = filter,
                Jobs = jobs ?? new PaginateResult<JobDto>()
            });
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Cannot load jobs: {ex.Message}";

            return View(new ListJobsViewModel
            {
                Filter = filter,
                Jobs = new PaginateResult<JobDto>()
            });
        }
    }

    [HttpGet("job/details/{id}")]
    public async Task<IActionResult> JobDetails(int id)
    {
        try
        {
            var job = await GetAsync<JobDto>($"api/jobs/{id}");

            if (job == null)
            {
                return NotFound();
            }

            return View("JobDetail", new JobDetailViewModel
            {
                Id = job.Id,
                Title = job.Title,
                Description = job.Description,
                Budget = job.Budget,
                Status = job.Status,
                Deadline = job.Deadline,
                CreatedAt = job.CreatedAt,
                EmployerProfileId = job.EmployerProfileId,
                EmployerName = job.EmployerName,
                CategoryId = job.CategoryId,
                CategoryName = job.CategoryName,
                ApplicationsCount = job.ApplicationsCount,
                Skills = job.Skills,
                Applications = job.Applications
            });
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction("MyJobs");
        }
    }


    [HttpGet("job/edit/{id}")]
    public async Task<IActionResult> EditJob(int id)
    {
        try
        {
            var job = await GetAsync<JobDto>($"api/jobs/{id}");

            var categories = await GetAsync<List<CategoryDto>>("api/categories");
            var skills = await GetAsync<List<SkillDto>>("api/skills/all");

            var model = new CreateJobViewModel
            {
                Title = job.Title,
                Description = job.Description,
                Budget = job.Budget,
                Deadline = job.Deadline,
                CategoryId = job.CategoryId.ToString(),
                ApplicationsCount = job.ApplicationsCount,

                SkillIds = job.Skills != null
                    ? skills.Where(s => job.Skills.Contains(s.Name)).Select(s => s.Id.ToString()).ToList()
                    : new List<string>(),

                Categories = categories,
                Skills = skills
            };

            ViewBag.IsEdit = true;
            ViewBag.JobId = id;
            ViewBag.IsDraft = job.Status == JobStatus.DRAFT;

            return View("JobForm", model);
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction("MyJobs");
        }
    }

    [HttpGet("jobs/duplicate/{id}")]
    public async Task<IActionResult> DuplicateJob(int id)
    {
        try
        {
            var job = await GetAsync<JobDto>($"api/jobs/{id}");
            if (job == null)
            {
                return NotFound();
            }

            var categories = await GetAsync<List<CategoryDto>>("api/categories");
            var skills = await GetAsync<List<SkillDto>>("api/skills/all");

            var model = new CreateJobViewModel
            {
                Title = job.Title,
                Description = job.Description,
                Budget = job.Budget,
                Deadline = job.Deadline,
                CategoryId = job.CategoryId.ToString(),
                ApplicationsCount = 0,
                SkillIds = job.Skills != null
                    ? skills.Where(s => job.Skills.Contains(s.Name)).Select(s => s.Id.ToString()).ToList()
                    : new List<string>(),
                Categories = categories,
                Skills = skills
            };

            ViewBag.IsEdit = false;
            ViewBag.IsDuplicate = true;
            ViewBag.JobId = null;

            return View("JobForm", model);
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction("MyJobs");
        }
    }

    [HttpPost("job/edit/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditJob(int id, CreateJobViewModel model, string submitAction)
    {
        try
        {
            if (model.AttachedImages != null && model.AttachedImages.Any())
            {
                var validImages = model.AttachedImages.Where(img => img.Length > 0).ToList();
                if (validImages.Count > 3)
                {
                    ModelState.AddModelError(string.Empty, "You can only attach up to 3 images!");
                    model.Categories = await GetAsync<List<CategoryDto>>("api/categories");
                    model.Skills = await GetAsync<List<SkillDto>>("api/skills/all");
                    ViewBag.IsEdit = true;
                    ViewBag.JobId = id;
                    return View("JobForm", model);
                }

                var imageUrls = new List<string>();
                foreach (var imgFile in validImages)
                {
                    var imgUrl = await UploadJobImageAsync("api/jobs/upload-image", imgFile);
                    if (!string.IsNullOrEmpty(imgUrl))
                    {
                        imageUrls.Add(imgUrl);
                    }
                }

                if (imageUrls.Any())
                {
                    var attachmentsHtml = "<div class='job-attachments mt-4'><h6 class='fw-bold text-dark mb-2'><i class='bi bi-paperclip'></i> Anh dinh kem:</h6><div class='d-flex gap-2 flex-wrap'>";
                    foreach (var url in imageUrls)
                    {
                        attachmentsHtml += $"<a href='{url}' target='_blank'><img src='{url}' style='max-height: 150px; border-radius: 8px; border: 1px solid #dee2e6;' /></a>";
                    }
                    attachmentsHtml += "</div></div>";
                    model.Description += attachmentsHtml;
                }
            }

            int? categoryId = null;
            string? newCategoryName = null;
            if (int.TryParse(model.CategoryId, out int catId))
            {
                categoryId = catId;
            }
            else if (!string.IsNullOrWhiteSpace(model.CategoryId))
            {
                newCategoryName = model.CategoryId;
            }

            var skills = new List<int>();
            var newSkills = new List<string>();
            if (model.SkillIds != null)
            {
                foreach (var s in model.SkillIds)
                {
                    if (int.TryParse(s, out int skId))
                    {
                        skills.Add(skId);
                    }
                    else if (!string.IsNullOrWhiteSpace(s))
                    {
                        newSkills.Add(s);
                    }
                }
            }

            var dto = new UpdateJobDto
            {
                Title = model.Title,
                Description = model.Description,
                Budget = model.Budget,
                CategoryId = categoryId,
                NewCategoryName = newCategoryName,
                Deadline = model.Deadline,
                Skills = skills,
                NewSkills = newSkills,
                Publish = submitAction == "publish"
            };

            await PutAsync($"api/jobs/{id}", dto);

            TempData["Success"] = submitAction switch
            {
                "publish" => "Job posted successfully!",
                "draft" => "Draft saved successfully!",
                _ => "Project updated successfully!"
            };

            return RedirectToAction("JobDetails", new { id });
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;

            // reload dropdowns
            model.Categories = await GetAsync<List<CategoryDto>>("api/categories");
            model.Skills = await GetAsync<List<SkillDto>>("api/skills/all");

            ViewBag.IsEdit = true;
            ViewBag.JobId = id;

            return View("JobForm", model);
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
                TempData["Success"] = "Change password successful!";
                return RedirectToAction("ChangePassword");
            }

            TempData["Error"] = "Change password failed!";
            return RedirectToAction("ChangePassword");
        }
        catch (Exception e)
        {
            TempData["Error"] = e.Message;
            return RedirectToAction("ChangePassword");
        }
    }

    private static List<KeyValuePair<string, string>> BuildQueryParams(FilterJobDto filter)
    {
        var queryParams = new List<KeyValuePair<string, string>>();

        if (!string.IsNullOrWhiteSpace(filter.Keyword))
            queryParams.Add(new KeyValuePair<string, string>("keyword", filter.Keyword.Trim()));

        if (!string.IsNullOrWhiteSpace(filter.EmployerKeyword))
            queryParams.Add(new KeyValuePair<string, string>("employerKeyword", filter.EmployerKeyword.Trim()));

        if (filter.Status.HasValue)
            queryParams.Add(new KeyValuePair<string, string>("status", ((int)filter.Status.Value).ToString()));

        if (filter.CategoryId.HasValue)
            queryParams.Add(new KeyValuePair<string, string>("categoryId", filter.CategoryId.ToString()));

        if (filter.EmployerProfileId.HasValue)
            queryParams.Add(new KeyValuePair<string, string>("employerProfileId", filter.EmployerProfileId.ToString()));

        if (filter.MinBudget.HasValue)
            queryParams.Add(new KeyValuePair<string, string>("minBudget", filter.MinBudget.ToString()));

        if (filter.MaxBudget.HasValue)
            queryParams.Add(new KeyValuePair<string, string>("maxBudget", filter.MaxBudget.ToString()));

        if (filter.CreatedFrom.HasValue)
            queryParams.Add(new KeyValuePair<string, string>("createdFrom", filter.CreatedFrom.Value.ToString("yyyy-MM-dd")));

        if (filter.CreatedTo.HasValue)
            queryParams.Add(new KeyValuePair<string, string>("createdTo", filter.CreatedTo.Value.ToString("yyyy-MM-dd")));

        if (filter.DeadlineFrom.HasValue)
            queryParams.Add(new KeyValuePair<string, string>("deadlineFrom", filter.DeadlineFrom.Value.ToString("yyyy-MM-dd")));

        if (filter.DeadlineTo.HasValue)
            queryParams.Add(new KeyValuePair<string, string>("deadlineTo", filter.DeadlineTo.Value.ToString("yyyy-MM-dd")));

        if (filter.SkillIds.Count > 0)
        {
            foreach (var skillId in filter.SkillIds)
            {
                queryParams.Add(new KeyValuePair<string, string>(
                   "skillIds",
                   skillId.ToString())
                );
            }
        }

        if (!string.IsNullOrWhiteSpace(filter.SortBy))
            queryParams.Add(new KeyValuePair<string, string>("sortBy", filter.SortBy));

        queryParams.Add(new KeyValuePair<string, string>("isDescending", filter.IsDescending.ToString()));
        queryParams.Add(new KeyValuePair<string, string>("page", (filter.Page == 0 ? 1 : filter.Page).ToString()));
        queryParams.Add(new KeyValuePair<string, string>("pageSize", filter.PageSize.ToString()));

        return queryParams;
    }

    [HttpGet("freelancer-profile/{id}")]
    public async Task<IActionResult> FreelancerProfile(int id)
    {
        try
        {
            var profile = await GetAsync<FreelancerCvDto>($"api/employer/freelancer-profile/{id}");
            if (profile != null)
            {
                var reviews = await GetAsync<List<ReviewDto>>($"api/reviews/user/{profile.AccountId}");
                ViewBag.Reviews = reviews ?? new List<ReviewDto>();
            }
            return View(profile);
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Cannot load freelancer profile: " + ex.Message;
            return RedirectToAction("Applications");
        }
    }

    [HttpPost("reviews/create")]
    public async Task<IActionResult> CreateReview(CreateReviewDto dto)
    {
        try
        {
            var success = await PostAsync<CreateReviewDto, object>("api/reviews", dto);
            TempData["Success"] = "Review submitted successfully!";
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Failed to submit review: " + ex.Message;
        }
        return RedirectToAction("Applications");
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

    [HttpPost("report-freelancer")]
    public async Task<IActionResult> ReportFreelancer([FromForm] int reportedUserId, [FromForm] string reason, [FromForm] string? description)
    {
        try
        {
            var dto = new CreateReportDto
            {
                ReportUserId = reportedUserId,
                Reason = reason,
                Description = description
            };

            var result = await PostAsync<CreateReportDto, ApiResult<bool>>("api/employer/report", dto);
            if (result != null && result.Success)
            {
                TempData["Success"] = result.Message ?? "Report submitted successfully! The administration will review it soon.";
            }
            else
            {
                TempData["Error"] = result?.Message ?? "Failed to submit report.";
            }
        }
        catch (Exception ex)
        {
            TempData["Error"] = "An error occurred while submitting the report: " + ParseErrorMessage(ex.Message);
        }

        var referer = Request.Headers["Referer"].ToString();
        return Redirect(string.IsNullOrEmpty(referer) ? "/employer/applications" : referer);
    }
}