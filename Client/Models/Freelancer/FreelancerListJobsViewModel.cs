using BusinessObjects.Common;
using BusinessObjects.DTOs;

namespace Client.Models.Freelancer;

public class FreelancerListJobsViewModel
{
    public FreelancerFilterJobDto Filter { get; set; } = new();
    public PaginateResult<FreelancerJobDto> Jobs { get; set; } = new();
}
