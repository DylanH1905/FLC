using BusinessObjects.DTOs;
using BusinessObjects.Models;
using Client.Models.Skills;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace Client.Controllers
{
    [Route("categories")]
    [Authorize(Roles = "ADMIN")]
    public class CategoriesController : BaseController
    {
        public CategoriesController(IHttpClientFactory factory) : base(factory)
        {
        }

        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] string? sortBy = "id_desc", [FromQuery] string? keyword = null)
        {
            try
            {
                var categories = await GetAsync<List<Category>>("api/categories") ?? new List<Category>();

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    categories = categories.Where(c => c.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();
                }

                categories = sortBy switch
                {
                    "id_asc" => categories.OrderBy(c => c.Id).ToList(),
                    "name_asc" => categories.OrderBy(c => c.Name).ToList(),
                    "name_desc" => categories.OrderByDescending(c => c.Name).ToList(),
                    _ => categories.OrderByDescending(c => c.Id).ToList()
                };

                ViewData["SortBy"] = sortBy;
                ViewData["Keyword"] = keyword;

                return View(categories);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Cannot load categories: " + ex.Message;
                return View(new List<Category>());
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["Error"] = "Category name cannot be empty!";
                return RedirectToAction("Index");
            }

            try
            {
                var success = await PostAsync<object, object>("api/categories", new { Name = name.Trim() });
                if (success != null)
                {
                    TempData["Success"] = "Category added successfully!";
                }
                else
                {
                    TempData["Error"] = "Failed to add category.";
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
                TempData["Error"] = "Category name cannot be empty!";
                return RedirectToAction("Index");
            }

            try
            {
                await PutOrThrowAsync($"api/categories/{id}", new { Name = name.Trim() });
                TempData["Success"] = "Category updated successfully!";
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
                var success = await DeleteAsync($"api/categories/{id}");
                if (success)
                {
                    TempData["Success"] = "Category deleted successfully!";
                }
                else
                {
                    TempData["Error"] = "Failed to delete category.";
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
