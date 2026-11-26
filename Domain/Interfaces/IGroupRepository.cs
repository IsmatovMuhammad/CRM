using System.Text.RegularExpressions;
using Domain.Filters;
using Domain.Models;

namespace Domain.Interfaces;

public interface IGroupRepository
{
    Task<bool> AddGroupAsync(Groups group);
    Task<bool> DeleteGroupAsync(int id);
    Task<bool> UpdateGroupAsync(Groups group);
    Task<Groups> GetGroup(GroupFilters groupFilters, int id);
    Task<List<Groups>> GetGroups(GroupFilters groupFilters);
    Task<int> GetStudentsPerGroup(GroupFilters groupFilters);
    Task<int> GetEmptyGroups(GroupFilters groupFilters);

}
