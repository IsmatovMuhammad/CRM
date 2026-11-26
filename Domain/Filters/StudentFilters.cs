namespace Domain.Filters;

public class StudentFilters
{
    public string? Fullname { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public DateOnly? EnrollmentDate { get; set; }
}
