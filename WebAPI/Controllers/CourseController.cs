using Application.DTOs.Course;
using Application.Interfaces;
using Application.Responses;
using Application.Service;
using Domain.Filter;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;


[ApiController]
[Route("api/[controller]")]

public class CourseController(
    ICourseService courseService,
    ILogger<CourseController> logger
    ) : ControllerBase
{
    private ICourseService service = courseService;
    private ILogger<CourseController> _logger = logger;

    [HttpGet]
    public async Task<ApiResponse<List<CourseResponseDto>>> GetCourses([FromQuery] CourseFilter? courseFilter)
    {
        return await service.GetCoursesAsync(courseFilter);
    }

    [HttpPost]
    public async Task<ApiResponse<bool>> AddCourse(CourseCreateDto course)
    {
        return await service.AddCourseAsync(course);
    }

    [HttpDelete]
    public async Task<ApiResponse<bool>> DeleteCourse(int id)
    {
        return await service.DeleteCourseAsync(id);
    }

    [HttpPut]
    public async Task<ApiResponse<bool>> UpdateCourse(int id, CourseUpdateDto course)
    {
        return await service.UpdateCourseAsync(id, course);
    }

    [HttpGet("{id:int}")]
    public async Task<ApiResponse<CourseResponseDto>> GetCourse([FromQuery] CourseFilter? courseFilter, int id)
    {
        return await service.GetCourseAsync(courseFilter, id);
    }

    [HttpGet("least-popular")]
    public async Task<ApiResponse<int>> GetLeastPopularCourses([FromQuery] CourseFilter? courseFilter)
    {
        return await service.GetLeastPopularCourses(courseFilter);
    }

    [HttpGet("top-tree")]
    public async Task<ApiResponse<List<Course>>> GetTopThreeCourses([FromQuery] CourseFilter? courseFilter)
    {
        return await service.GetTopThreeCourses(courseFilter);
    }

    [HttpGet("students-per-course")]
    public async Task<ApiResponse<int>> GetStudentsPerCourse([FromQuery] CourseFilter? courseFilter)
    {
        return await service.GetStudentsPerCourse(courseFilter);
    }

    [HttpGet("total-count")]
    public async Task<ApiResponse<int>> GetTotalCoursesCount([FromQuery] CourseFilter? courseFilter)
    {
        return await service.GetTotalCoursesCountAsync(courseFilter);
    }
}