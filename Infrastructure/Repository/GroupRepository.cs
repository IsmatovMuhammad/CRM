using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using Dapper;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class GroupRepository(DataBase data1) : IGroupRepository
{
    private DataBase data = data1;
    public async Task<bool> AddGroupAsync(Groups group)
    {
        data.Groupes.Add(group);
        var res = await data.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> DeleteGroupAsync(int id)
    {
        var del = await data.Groupes.FirstOrDefaultAsync(x => x.CourseId == id);
        if(del != null)
        {
            data.Groupes.Remove(del);
        }
        var res = await data.SaveChangesAsync();
        return res > 0;
    }

    public async Task<int> GetEmptyGroups(GroupFilters groupFilters)
    {
        return await data.Groupes.Where(x => x.GroupName.Any())
        .Select(x => x.GroupsId).FirstOrDefaultAsync();
    }


    public async Task<Groups> GetGroup(GroupFilters groupFilters, int id)
    {
        var res = await data.Groupes.FirstOrDefaultAsync(x => x.GroupsId == id);
        return res??new();
    }

    public async Task<List<Groups>> GetGroups(GroupFilters groupFilters)
    {
        return await data.Groupes.ToListAsync();
    }

    public async Task<int> GetStudentsPerGroup(GroupFilters groupFilters)
    {
        return await data.Groupes.CountAsync();
    }


    public async Task<bool> UpdateGroupAsync(Groups group)
    {
        var upd = await data.Groupes.FirstOrDefaultAsync(x => x.GroupsId == group.GroupsId);
        if(upd != null)
        {
            upd.GroupName = group.GroupName;
            upd.CourseId = group.CourseId;
            upd.MentorId = group.MentorId;
            upd.StartDate = group.StartDate;
            upd.EndDate = group.EndDate;
        }
        var res = await data.SaveChangesAsync();
        return res > 0;
    }

}
