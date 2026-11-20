    using Dapper;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class StudentGroupRepository(DataBase dataBase) : IStudentGroupRepository
{
    private DataBase data = dataBase;
    public async Task<bool> AddStudentGroup(StudentGroup studentGroup)
    {
        data.StudentGroups.Add(studentGroup);
        var res = await data.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> DeleteStudentGroup(int id)
    {
        var del = await data.StudentGroups.FirstOrDefaultAsync(x => x.StudentGroupId == id);
        if(del != null)
        {
            data.StudentGroups.Remove(del);
        }
        var res = await data.SaveChangesAsync();
        return res > 0;
    }

    public async Task<int> GetAllStartDates()
    {
        return 0;
    }


    public async Task<StudentGroup> GetStudentGroup(int id)
    {
        var res = await data.StudentGroups.FirstOrDefaultAsync(x => x.StudentGroupId == id);
        return res??new();
    }

    public async Task<List<StudentGroup>> GetStudentGroups()
    {
        return await data.StudentGroups.ToListAsync();
    }

    public async Task<bool> UpdateStudentGroup(StudentGroup studentGroup)
    {
        var upd = await data.StudentGroups.FirstOrDefaultAsync(x => x.StudentGroupId == studentGroup.StudentGroupId);
        if(upd != null)
        {
            upd.StudentId = studentGroup.StudentId;
            upd.GroupId = studentGroup.GroupId;
            upd.Status = studentGroup.Status;
        }
        var res = await data.SaveChangesAsync();
        return res > 0;
    }

}
