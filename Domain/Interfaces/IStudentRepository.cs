using Domain.Filters;
using Domain.Models;

namespace Domain.Interfaces;

public interface IStudentRepository
{
    Task<bool> AddStudentAsync(Student student);
    Task<bool> UpdateStudentAsync(Student student);
    Task<bool> DeleteStudentAsync(int id);
    Task<Student> GetStudentAsync(StudentFilters studentFilters, int id);
    Task<List<Student>> GetStudentsAsync(StudentFilters studentFilters);
    Task<int> GetTotalStudentsCountAsync(StudentFilters studentFilters);
    Task<List<StudentGroup>> GetStudentsWithGroupsAsync(StudentFilters studentFilters);
    Task<List<StudentGroup>> GetStudentsWithoutGroupsAsync(StudentFilters studentFilters);
    Task<List<StudentGroup>> GetDroppedOutStudents(StudentFilters studentFilters);
    Task<List<StudentGroup>> GetGraduatedStudents(StudentFilters studentFilters);
}
