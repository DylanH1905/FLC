using BusinessObjects.Common;
using BusinessObjects.DTOs;

namespace Client.Models.Skills
{
    public class ListSkillsViewModel
    {
        public FilterSkillDto Filter { get; set; } = new();
        public PaginateResult<SkillDto> Skills { get; set; } = new();

        public bool HasFilter()
        {
            return !string.IsNullOrWhiteSpace(Filter.Keyword);
        }
    }
}
