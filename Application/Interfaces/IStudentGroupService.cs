using Application.DTOs.StudentGroup;
using Application.Responses;
using Domain.Filters;
using Domain.Models;

namespace Application.Interfaces;

public interface IStudentGroupService
{
    Task<ApiResponse<bool>> AddStudentGroup(StudentGroupCreateDto studentGroup);
    Task<ApiResponse<bool>> DeleteStudentGroup(int id);
    Task<ApiResponse<bool>> UpdateStudentGroup(int id, StudentGroupUpdateDto studentGroup);
    Task<ApiResponse<StudentGroupResponseDto>> GetStudentGroup(StudentGroupFilter? studentGroupFilter, int id);
    Task<ApiResponse<List<StudentGroupResponseDto>>> GetStudentGroups(StudentGroupFilter? studentGroupFilter);
    Task<ApiResponse<int>> GetAllStartDates(StudentGroupFilter? studentGroupFilter);
}
