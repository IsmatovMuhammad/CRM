using System.ComponentModel.DataAnnotations;
using System.Runtime.ExceptionServices;

namespace Domain.Models;

public class Mentor
{
    [Key]
    public int MentorId { get; set; }

    [Required]
    [MaxLength(100)]
    public string FullName { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    [EmailAddress]
    public string Email { get; set; } = null!;

    [Required]
    [MaxLength(20)]
    [Phone]
    public string Phone { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string Specialization { get; set; } = null!;
}