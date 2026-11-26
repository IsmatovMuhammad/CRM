using System.Text.RegularExpressions;
using Application.DTOs.Group;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces;

public interface IGroupService
{
    Task<ApiResponse<bool>> AddGroupAsync(GroupCreateDto group);
    Task<ApiResponse<bool>> DeleteGroupAsync(int id);
    Task<ApiResponse<bool>> UpdateGroupAsync(int id, GroupUpdateDto group);
    Task<ApiResponse<GroupResponseDto>> GetGroup(GroupFilters? groupFilters, int id);
    Task<ApiResponse<List<GroupResponseDto>>> GetGroups(GroupFilters? groupFilters);
    Task<ApiResponse<int>> GetStudentsPerGroup(GroupFilters? groupFilters);
    Task<ApiResponse<int>> GetEmptyGroups(GroupFilters? groupFilters);
}
