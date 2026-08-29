using BusinessObjects.Common;
using BusinessObjects.DTOs;
using Client.Models.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.WebUtilities;

namespace Client.Controllers
{
    [Route("users")]
    [Authorize(Policy = "AdminOnly")]
    public class UsersController : BaseController
    {
        public UsersController(IHttpClientFactory factory) : base(factory)
        {
        }

        public async Task<IActionResult> Index(FilterUserDto filter, [FromQuery] int? page)
        {
            try
            {
                if (page != null)
                {
                    filter.Page = (int)page;
                }

                var queries = BuildQueryParams(filter);

                var url = QueryHelpers.AddQueryString("api/users", queries);

                var data = await GetAsync<PaginateResult<UserDto>>(url);

                var roles = await GetAsync<List<RoleDto>>("api/roles");

                Console.WriteLine(roles.Count);

                ViewBag.Roles = new SelectList(roles, "Id", "Name");

                return View(new ListUsersViewModel
                {
                    Filter = filter,
                    Users = data ?? new PaginateResult<UserDto>()
                });
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Cannot load jobs: {ex.Message}";

                return View(new ListUsersViewModel
                {
                    Filter = filter,
                    Users = new PaginateResult<UserDto>()
                });
            }
        }

        private static List<KeyValuePair<string, string>> BuildQueryParams(FilterUserDto filter)
        {
            var queryParams = new List<KeyValuePair<string, string>>();

            if (!string.IsNullOrWhiteSpace(filter.Keyword))
                queryParams.Add(new KeyValuePair<string, string>("keyword", filter.Keyword));

            if (filter.Status.HasValue)
                queryParams.Add(new KeyValuePair<string, string>("status", ((int)filter.Status.Value).ToString()));

            if (filter.CreatedFrom.HasValue)
                queryParams.Add(new KeyValuePair<string, string>("createdFrom", filter.CreatedFrom.Value.ToString("yyyy-MM-dd")));

            if (filter.CreatedTo.HasValue)
                queryParams.Add(new KeyValuePair<string, string>("createdTo", filter.CreatedTo.Value.ToString("yyyy-MM-dd")));

            if (filter.RoleIds.Count > 0)
            {
                foreach (var roleId in filter.RoleIds)
                {
                    queryParams.Add(new KeyValuePair<string, string>(
                       "roleIds",
                       roleId.ToString())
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

        [HttpPost]
        [Route("deactivate")]
        public async Task<IActionResult> Deactivate([FromQuery] int id)
        {
            try
            {
                var result = await PostAsync<string, ApiResult<bool>>($"api/users/deactivate/{id}", null);

                if (!result.Success)
                {
                    return StatusCode(500, result);
                }
                return Json(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResult<bool>.Fail(ex.Message));
            }
        }

        [HttpPost]
        [Route("activate")]
        public async Task<IActionResult> Activate([FromQuery] int id)
        {
            try
            {
                var result = await PostAsync<string, ApiResult<bool>>($"api/users/activate/{id}", null);

                if (!result.Success)
                {
                    return StatusCode(500, result);
                }
                return Json(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResult<bool>.Fail(ex.Message));
            }
        }

        [HttpGet("Detail")]
        public async Task<IActionResult> Detail([FromQuery] int id)
        {
            try
            {
                var user = await GetAsync<UserDto>($"api/users/{id}");
                if (user == null) return NotFound();

                var roles = await GetAsync<List<RoleDto>>("api/roles");
                ViewBag.Roles = new SelectList(roles, "Id", "Name", user.RoleId);

                return View("Detail", user);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Cannot load user details: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        [HttpGet("detail/{id}")]
        public async Task<IActionResult> DetailRoute(int id)
        {
            return await Detail(id);
        }

        [HttpPost("update")]
        public async Task<IActionResult> Update([FromForm] AdminUpdateUserDto dto)
        {
            try
            {
                var result = await PutAsync<AdminUpdateUserDto, ApiResult<bool>>($"api/users/{dto.Id}", dto);
                if (result != null && result.Success)
                {
                    TempData["Success"] = result.Message ?? "User information updated successfully!";
                }
                else
                {
                    TempData["Error"] = result?.Message ?? "Failed to update user information!";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while updating the user: " + ParseErrorMessage(ex.Message);
            }

            return RedirectToAction("Detail", new { id = dto.Id });
        }
    }
}
