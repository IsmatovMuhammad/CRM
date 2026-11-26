using Domain.Filters;
using Domain.Models;

namespace Domain.Interfaces;

public interface IStudentGroupRepository
{
    Task<bool> AddStudentGroup(StudentGroup studentGroup);
    Task<bool> DeleteStudentGroup(int id);
    Task<bool> UpdateStudentGroup(StudentGroup studentGroup);
    Task<StudentGroup> GetStudentGroup(StudentGroupFilter studentFilters, int id);
    Task<List<StudentGroup>> GetStudentGroups(StudentGroupFilter studentFilters);
    Task<int> GetAllStartDates(StudentGroupFilter studentFilters);
}
