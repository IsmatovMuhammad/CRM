using System.Text.RegularExpressions;
using Application.DTOs.Group;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]

public class GroupController(
    IGroupService groupService,
    ILogger<GroupController> logger
    ) : ControllerBase
{
    private IGroupService service = groupService;
    private ILogger<GroupController> _logger = logger;

    [HttpGet]
    public async Task<ApiResponse<List<GroupResponseDto>>> GetGroups([FromQuery] GroupFilters groupFilters)
    {
        return await service.GetGroups(groupFilters);
    }

    [HttpPost]
    public async Task<ApiResponse<bool>> AddGroup(GroupCreateDto group)
    {
        return await service.AddGroupAsync(group);
    }

    [HttpDelete]
    public async Task<ApiResponse<bool>> DeleteGroup(int id)
    {
        return await service.DeleteGroupAsync(id);
    }

    [HttpPut]
    public async Task<ApiResponse<bool>> UpdateGroup(int id, GroupUpdateDto group)
    {
        return await service.UpdateGroupAsync(id, group);
    }

    [HttpGet("{id:int}")]
    public async Task<ApiResponse<GroupResponseDto>> GetGroup([FromQuery] GroupFilters groupFilters, int id)
    {
        return await service.GetGroup(groupFilters, id);
    }

    [HttpGet("student-per-group")]
    public async Task<ApiResponse<int>> GetStudentsPerGroup([FromQuery] GroupFilters groupFilters)
    {
        return await service.GetStudentsPerGroup(groupFilters);
    }

    [HttpGet("empty-group")]
    public async Task<ApiResponse<int>> GetEmptyGroups([FromQuery] GroupFilters groupFilters)
    {
        return await service.GetEmptyGroups(groupFilters);
    }
}
