using BusinessObjects.Common;
using BusinessObjects.DTOs;

namespace Client.Models.Jobs
{
    public class ListJobsViewModel
    {
        public FilterJobDto Filter { get; set; } = new();
        public PaginateResult<JobDto> Jobs { get; set; } = new();

        public bool HasFilter()
        {
            return
                !string.IsNullOrWhiteSpace(Filter.Keyword)
                || !string.IsNullOrWhiteSpace(Filter.EmployerKeyword)
                || Filter.Status.HasValue
                || Filter.MinBudget.HasValue
                || Filter.MaxBudget.HasValue
                || Filter.SkillIds.Count > 0
                || Filter.CreatedFrom.HasValue
                || Filter.CreatedTo.HasValue;
        }
    }
}
