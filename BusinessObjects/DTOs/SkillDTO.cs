using System;

namespace BusinessObjects.DTOs
{
    public class SkillDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
    }

    public class FilterSkillDto
    {
        public string? Keyword { get; set; }
        public string? SortBy { get; set; } = "id_desc";
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
