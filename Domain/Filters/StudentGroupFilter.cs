using Domain.Enum;

namespace Domain.Filters;

public class StudentGroupFilter
{
    public int StudentId { get; set; }
    public int GroupId { get; set; }
    public StudentGroupStatus Status { get; set; }
}
