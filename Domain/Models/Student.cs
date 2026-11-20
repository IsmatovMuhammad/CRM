using System.ComponentModel.DataAnnotations;

namespace Domain.Models;

public class Student
{
    [Key]
    public int StudentId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Fullname { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    [EmailAddress]
    public string Email { get; set; } = null!;

    [Required]
    [MaxLength(20)]
    [Phone]
    public string Phone { get; set; } = null!;
    public DateOnly EnrollmentDate { get; set; }

    public List<Course>? Courses { get; set; }
}