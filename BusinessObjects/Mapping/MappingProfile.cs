using AutoMapper;
using BusinessObjects.DTOs;
using BusinessObjects.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BusinessObjects.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Skill, SkillDto>();
            CreateMap<Category, CategoryDto>();
            CreateMap<Role, RoleDto>();

            CreateMap<FreelancerProfile, FreelancerPersonalInfoDto>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.Account != null ? src.Account.FullName : ""))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Account != null ? src.Account.Email : ""));

            CreateMap<FreelancerProfile, FreelancerCvDto>();

            CreateMap<Job, JobDto>()
                .ForMember(dest => dest.EmployerName, opt => opt.MapFrom(src => 
                    src.EmployerProfile != null && src.EmployerProfile.Account != null 
                        ? src.EmployerProfile.Account.FullName 
                        : (src.EmployerProfile != null ? src.EmployerProfile.CompanyName : "")))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => 
                    src.Category != null ? src.Category.Name : ""))
                .ForMember(dest => dest.ApplicationsCount, opt => opt.MapFrom(src => 
                    src.Applications != null ? src.Applications.Count : 0))
                .ForMember(dest => dest.Skills, opt => opt.MapFrom(src => 
                    src.JobSkills != null && src.JobSkills.Any()
                        ? src.JobSkills.Select(js => js.Skill.Name).ToList() 
                        : new List<string>()))
                .ForMember(dest => dest.EmployerCompanyName, opt => opt.MapFrom(src => 
                    src.EmployerProfile != null ? src.EmployerProfile.CompanyName : ""))
                .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(src => 
                    src.EmployerProfile != null ? src.EmployerProfile.CompanyName : ""))
                .ForMember(dest => dest.EmployerDescription, opt => opt.MapFrom(src => 
                    src.EmployerProfile != null ? src.EmployerProfile.Description : ""))
                .ForMember(dest => dest.EmployerEmail, opt => opt.MapFrom(src => 
                    src.EmployerProfile != null && !string.IsNullOrEmpty(src.EmployerProfile.Email)
                        ? src.EmployerProfile.Email 
                        : (src.EmployerProfile != null && src.EmployerProfile.Account != null ? src.EmployerProfile.Account.Email : "")))
                .ForMember(dest => dest.EmployerPhone, opt => opt.MapFrom(src => 
                    src.EmployerProfile != null ? src.EmployerProfile.Phone : ""))
                .ForMember(dest => dest.EmployerAddress, opt => opt.MapFrom(src => 
                    src.EmployerProfile != null ? src.EmployerProfile.Address : ""))
                .ForMember(dest => dest.EmployerLogo, opt => opt.MapFrom(src => 
                    src.EmployerProfile != null ? src.EmployerProfile.Logo : ""));

            CreateMap<User, UserDto>()
                .ForMember(d => d.Name, o => o.MapFrom(s => s.FullName))
                .ForMember(d => d.Status, o => o.MapFrom(s => s.IsActive ? 1 : 0))
                .ForMember(d => d.Role, o => o.MapFrom(s => s.Role != null ? s.Role.Name : ""));

            CreateMap<Application, ApplicationHistoryDto>()
                .ForMember(dest => dest.JobTitle, opt => opt.MapFrom(src => src.Job != null ? src.Job.Title : ""))
                .ForMember(dest => dest.Budget, opt => opt.MapFrom(src => src.Job != null ? src.Job.Budget : 0))
                .ForMember(dest => dest.Deadline, opt => opt.MapFrom(src => src.Job != null ? src.Job.Deadline : null))
                .ForMember(dest => dest.Submission, opt => opt.MapFrom(src => src.JobSubmission))
                .ForMember(dest => dest.EmployerName, opt => opt.MapFrom(src => 
                    src.Job != null && src.Job.EmployerProfile != null && src.Job.EmployerProfile.Account != null 
                        ? src.Job.EmployerProfile.Account.FullName 
                        : ""))
                .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(src => 
                    src.Job != null && src.Job.EmployerProfile != null ? src.Job.EmployerProfile.CompanyName : ""))
                .ForMember(dest => dest.Logo, opt => opt.MapFrom(src => 
                    src.Job != null && src.Job.EmployerProfile != null ? src.Job.EmployerProfile.Logo : ""));

            CreateMap<JobSubmission, JobSubmissionDto>();
            CreateMap<JobSubmissionEvidence, JobSubmissionEvidenceDto>();

            CreateMap<Application, EmployerApplicationDto>()
                .ForMember(dest => dest.JobTitle, opt => opt.MapFrom(src => src.Job.Title))
                .ForMember(dest => dest.FreelancerAccountId, opt => opt.MapFrom(src => src.FreelancerProfile.AccountId))
                .ForMember(dest => dest.FreelancerName, opt => opt.MapFrom(src => src.FreelancerProfile.Account.FullName))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.Submission, opt => opt.MapFrom(src => src.JobSubmission))
                .ForMember(dest => dest.IsReviewed, opt => opt.Ignore());

            CreateMap<Report, ReportDto>()
                .ForMember(dest => dest.CreatedOn, opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(dest => dest.ReporterName, opt => opt.MapFrom(src => 
                    src.Reporter != null ? src.Reporter.FullName : ""))
                .ForMember(dest => dest.ReportedUserName, opt => opt.MapFrom(src => 
                    src.ReportedUser != null ? src.ReportedUser.FullName : ""))
                .ForMember(dest => dest.ResolverName, opt => opt.MapFrom(src => 
                    src.Resolver != null ? src.Resolver.FullName : ""));

            CreateMap<Review, ReviewDto>()
                .ForMember(dest => dest.ReviewerName, opt => opt.MapFrom(src => 
                    src.Reviewer != null ? src.Reviewer.FullName : ""));
        }
    }
}
