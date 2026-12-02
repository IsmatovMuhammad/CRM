using Application.DTOs.StudentGroup;
using Application.Interfaces;
using Application.Responses;
using Application.Service;
using Domain.Filters;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]

public class StudentGroupController(
    IStudentGroupService studentGroupService,
    ILogger<StudentGroupController> logger 
    ) : ControllerBase
{
    private IStudentGroupService service = studentGroupService;
    private ILogger<StudentGroupController> _logger = logger;

    [HttpGet]
    public async Task<ApiResponse<List<StudentGroupResponseDto>>> GetStudentGroups([FromQuery] StudentGroupFilter studentGroupFilter)
    {
        return await service.GetStudentGroups(studentGroupFilter);
    }

    [HttpGet("{id:int}")]
    public async Task<ApiResponse<StudentGroupResponseDto>> GetStudentGroup([FromQuery] StudentGroupFilter studentGroupFilter, int id)
    {
        return await service.GetStudentGroup(studentGroupFilter, id);
    }

    [HttpPost]
    public async Task<ApiResponse<bool>> AddStudentGroup(StudentGroupCreateDto studentGroup)
    {
        return await service.AddStudentGroup(studentGroup);
    }

    [HttpDelete]
    public async Task<ApiResponse<bool>> DeletedStudentGroup(int id)
    {
        return await service.DeleteStudentGroup(id);
    }

    [HttpPut]
    public async Task<ApiResponse<bool>> UpdateStudentGroup(int id, StudentGroupUpdateDto studentGroup)
    {
        return await service.UpdateStudentGroup(id, studentGroup);
    }

    [HttpGet("start-dates")]
    public async Task<ApiResponse<int>> GetAllStartDates([FromQuery] StudentGroupFilter studentGroupFilter)
    {
        return await service.GetAllStartDates(studentGroupFilter);
    }
}
