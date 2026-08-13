using BusinessObjects.Common;
using BusinessObjects.DTOs;

namespace Client.Models.Users
{
    public class ListUsersViewModel
    {
        public FilterUserDto Filter { get; set; } = new();
        public PaginateResult<UserDto> Users { get; set; } = new();

        public bool HasFilter()
        {
            return
                !string.IsNullOrWhiteSpace(Filter.Keyword)  
                || Filter.Status.HasValue
                || Filter.RoleIds.Count > 0
                || Filter.CreatedFrom.HasValue
                || Filter.CreatedTo.HasValue;
        }
    }
}
