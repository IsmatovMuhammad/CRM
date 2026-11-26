namespace Domain.Filters;

public class GroupFilters
{
    public string? GroupName { get; set; }
    public int? CourseId { get; set; }
    public int? MentorId { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
}
