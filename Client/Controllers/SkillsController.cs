using BusinessObjects.Common;
using BusinessObjects.DTOs;
using Client.Models.Skills;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;

namespace Client.Controllers
{
    [Route("skills")]
    public class SkillsController : BaseController
    {
        public SkillsController(IHttpClientFactory factory) : base(factory)
        {
        }

        public async Task<IActionResult> Index(FilterSkillDto filter)
        {
            try
            {
                var queryParams = new Dictionary<string, string?>();

                if (!string.IsNullOrWhiteSpace(filter.Keyword))
                    queryParams["keyword"] = filter.Keyword;

                if (!string.IsNullOrWhiteSpace(filter.SortBy))
                    queryParams["sortBy"] = filter.SortBy;
                
                queryParams["page"] = filter.Page.ToString();
                queryParams["pageSize"] = "10";

                var url = QueryHelpers.AddQueryString("api/skills", queryParams!);
                
                var data = await GetAsync<PaginateResult<SkillDto>>(url);

                return View(new ListSkillsViewModel
                {
                    Filter = filter,
                    Skills = data ?? new PaginateResult<SkillDto>(),
                });
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Cannot load skills: "+ex.Message;

                return View(new ListSkillsViewModel
                {
                    Skills = new PaginateResult<SkillDto>()
                });
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["Error"] = "The skill name cannot be empty!";
                return RedirectToAction("Index");
            }

            try
            {
                var success = await PostAsync<object, object>("api/skills", new { Name = name });
                if (success != null)
                {
                    TempData["Success"] = "Skill added successfully!";
                }
                else
                {
                    TempData["Error"] = "Failed to add skill.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred: " + ParseErrorMessage(ex.Message);
            }

            return RedirectToAction("Index");
        }

        [HttpPost("edit")]
        public async Task<IActionResult> Edit(int id, string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["Error"] = "The skill name cannot be empty!";
                return RedirectToAction("Index");
            }

            try
            {
                await PutOrThrowAsync($"api/skills/{id}", new { Name = name });
                TempData["Success"] = "Skill updated successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred: " + ParseErrorMessage(ex.Message);
            }

            return RedirectToAction("Index");
        }

        [HttpPost("delete")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var success = await DeleteAsync($"api/skills/{id}");
                if (success)
                {
                    TempData["Success"] = "Skill deleted successfully!";
                }
                else
                {
                    TempData["Error"] = "Failed to delete skill.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred: " + ParseErrorMessage(ex.Message);
            }

            return RedirectToAction("Index");
        }
    }
}
