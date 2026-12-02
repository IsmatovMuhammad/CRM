using Application.DTOs.Student;
using Application.DTOs.StudentGroup;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]

public class StudentController(
    IStudentService studentService,
    ILogger<StudentController> logger
    ) : ControllerBase
{
    private IStudentService service = studentService;
    private ILogger<StudentController> _logger = logger;
    [HttpGet]
    public async Task<ApiResponse<List<StudentResponse>>> GetStudents([FromQuery] StudentFilters studentFilters)
    {
        return await service.GetStudentsAsync(studentFilters);
    }
    
    [HttpGet("{id:int}")]
    public async Task<ApiResponse<StudentResponse>> GetStduent([FromQuery] StudentFilters studentFilters, int id)
    {
        return await service.GetStudentAsync(studentFilters, id);
    }

    [HttpPost]
    public async Task<ApiResponse<bool>> AddStudent(StudentCreateDto student)
    {
        return await service.AddStudentAsync(student);
    }

    [HttpDelete]
    public async Task<ApiResponse<bool>> DeleteStudent(int id)
    {
        return await service.DeleteStudentAsync(id);
    }
    
    [HttpPut]
    public async Task<ApiResponse<bool>> UpdateStudent(int id, StudentUpdateDto student)
    {
        return await service.UpdateStudentAsync(id, student);
    }

    [HttpGet("total-student-count")]
    public async Task<ApiResponse<int>> GetTotalStudentCount([FromQuery] StudentFilters studentFilters)
    {
        return await service.GetTotalStudentsCountAsync(studentFilters);
    }

    [HttpGet("Student-with-group")]
    public async Task<ApiResponse<List<StudentGroupResponseDto>>> GetStudentWithGroup([FromQuery] StudentFilters studentFilters)
    {
        return await service.GetStudentsWithGroupsAsync(studentFilters);
    }

    [HttpGet("Student-without-group")]
    public async Task<ApiResponse<List<StudentGroupResponseDto>>> GetStudentWithoutGruop([FromQuery] StudentFilters studentFilters)
    {
        return await service.GetStudentsWithoutGroupsAsync(studentFilters);
    }

    [HttpGet("dropped-out-student")]
    public async Task<ApiResponse<List<StudentGroupResponseDto>>> GetDroppedOutStudent([FromQuery] StudentFilters studentFilters)
    {
        return await service.GetDroppedOutStudents(studentFilters);
    }

    [HttpGet("graduated-student")]
    public async Task<ApiResponse<List<StudentGroupResponseDto>>> GetGraduatedStudent([FromQuery] StudentFilters studentFilters)
    {
        return await service.GetGraduatedStudents(studentFilters);
    }
}
