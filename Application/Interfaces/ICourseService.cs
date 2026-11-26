using Application.DTOs.Course;
using Application.Responses;
using Domain.Filter;
using Domain.Models;

namespace Application.Interfaces;

public interface ICourseService
{ 
    Task<ApiResponse<bool>> AddCourseAsync(CourseCreateDto course);
    Task<ApiResponse<bool>> DeleteCourseAsync(int id);
    Task<ApiResponse<bool>> UpdateCourseAsync(int id, CourseUpdateDto course);
    Task<ApiResponse<CourseResponseDto>> GetCourseAsync(CourseFilter? courseFilter, int id);
    Task<ApiResponse<List<CourseResponseDto>>> GetCoursesAsync(CourseFilter? courseFilter);
    Task<ApiResponse<int>> GetTotalCoursesCountAsync(CourseFilter? courseFilter);
    Task<ApiResponse<int>> GetStudentsPerCourse(CourseFilter? courseFilter);
    Task<ApiResponse<int>> GetLeastPopularCourses(CourseFilter? courseFilter);
    Task<ApiResponse<List<Course>>> GetTopThreeCourses(CourseFilter? courseFilter);
}
