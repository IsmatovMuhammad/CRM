using Application.DTOs.Student;
using Application.DTOs.StudentGroup;
using Application.Responses;
using Domain.Filters;
using Domain.Models;

namespace Application.Interfaces;

public interface IStudentService
{
    Task<ApiResponse<bool>> AddStudentAsync(StudentCreateDto student);
    Task<ApiResponse<bool>> UpdateStudentAsync(int id, StudentUpdateDto student);
    Task<ApiResponse<bool>> DeleteStudentAsync(int id);
    Task<ApiResponse<StudentResponse>> GetStudentAsync(StudentFilters? studentFilters, int id);
    Task<ApiResponse<List<StudentResponse>>> GetStudentsAsync(StudentFilters? studentFilters);
    Task<ApiResponse<int>> GetTotalStudentsCountAsync(StudentFilters? studentFilters);
    Task<ApiResponse<List<StudentGroupResponseDto>>> GetStudentsWithGroupsAsync(StudentFilters? studentFilters);
    Task<ApiResponse<List<StudentGroupResponseDto>>> GetStudentsWithoutGroupsAsync(StudentFilters? studentFilters);
    Task<ApiResponse<List<StudentGroupResponseDto>>> GetDroppedOutStudents(StudentFilters? studentFilters);
    Task<ApiResponse<List<StudentGroupResponseDto>>> GetGraduatedStudents(StudentFilters? studentFilters);
}
