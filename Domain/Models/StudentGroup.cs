using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Domain.Enum;

namespace Domain.Models;

public class StudentGroup
{
    [Key]
    public int StudentGroupId { get; set; }
    public int StudentId { get; set; }
    public int GroupId { get; set; }
    public StudentGroupStatus Status { get; set; }

    public Student? Student { get; set; }
    public Groups? Groups { get; set; }
}