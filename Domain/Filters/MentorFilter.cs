namespace Domain.Filters;

public class MentorFilter
{
    public string? FullName { get; set; }
    public string? Email { get; set; } = null!;
    public string? Phone { get; set; } = null!;
    public string? Specialization { get; set; } = null!;
}
