using System.ComponentModel.DataAnnotations;

namespace Domain.Models;

public class Groups
{
    [Key]
    public int GroupsId { get; set; }

    [Required]
    [MaxLength(100)]
    public string GroupName { get; set; } = null!;

    public int CourseId { get; set; }
    public int MentorId { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    public Course? Course { get; set; }
    public Mentor? Mentor { get; set; }
}
