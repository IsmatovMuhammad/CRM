using System.Net;
using Application.DTOs.Mentor;
using Application.Interfaces;
using Application.Responses;
using Application.Service;
using Domain.Filters;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]

public class MentorController(
    IMentorService mentorService,
    ILogger<MentorController> logger
    ) : ControllerBase
{
    private IMentorService service = mentorService;
    private ILogger<MentorController> _logger = logger;
    
    [HttpGet]
    public async Task<ApiResponse<List<MentorResponseDto>>> GetMentors([FromQuery] MentorFilter mentorFilter)
    {
        return await service.GetMentors(mentorFilter);
    }

    [HttpGet("{id:int}")]
    public async Task<ApiResponse<MentorResponseDto>> GetMentor([FromQuery] MentorFilter mentorFilter, int id)
    {
        return await service.GetMentor(mentorFilter, id);
    }

    [HttpPost]
    public async Task<ApiResponse<bool>> AddMentor(MentorCreateDto mentor)
    {
        return await service.AddMentor(mentor);
    }

    [HttpDelete]
    public async Task<ApiResponse<bool>> DeletedMentor(int id)
    {
        return await service.DeleteMentor(id);
    }

    [HttpPut]
    public async Task<ApiResponse<bool>> UpdateMentor(int id, MentorUpdateDto mentor)
    {
        return await service.UpdateMentor(id, mentor);
    }

    [HttpGet("total-mentor-count")]
    public async Task<ApiResponse<int>> GetTotalMentorCount([FromQuery] MentorFilter mentorFilter)
    {
        return await service.GetTotalMentorsCount(mentorFilter);
    }

    [HttpGet("mentor-with most-student")]
    public async Task<ApiResponse<MentorResponseDto>> GetMentorWithMostStudent([FromQuery] MentorFilter mentorFilter)
    {
        return await service.GetMentorWithMostStudents(mentorFilter);
    }

    [HttpGet("mentor-with-multiole-course")]
    public async Task<ApiResponse<List<MentorResponseDto>>> GetMentorWithMultipleCourse([FromQuery] MentorFilter mentorFilter)
    {
        return await service.GetMentorsWithMultipleCourses(mentorFilter);
    }
}
