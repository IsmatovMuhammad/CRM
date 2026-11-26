using System.ComponentModel.DataAnnotations;
using Domain.Models;

namespace Domain.Filter;

public class CourseFilter
{
    public string? Title { get; set; } = null!;
    public string? Description { get; set; } = null!;
    public int? DurationWeeks { get; set; }    
}
