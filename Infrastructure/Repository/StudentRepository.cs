using System.Collections.Immutable;
using Dapper;
using Domain.Enum;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class StudentRepository(DataBase dataBase) : IStudentRepository
{
    private DataBase data = dataBase;

    public async Task<bool> AddStudentAsync(Student student)
    {
        data.Students.Add(student);
        var res = await data.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> DeleteStudentAsync(int id)
    {
        var del = await data.Students.FirstOrDefaultAsync(x => x.StudentId == id);
        if(del != null)
        {
            data.Students.Remove(del);
        }
        var res = await data.SaveChangesAsync();
        return res > 0;
    }

    public async Task<List<StudentGroup>> GetDroppedOutStudents(StudentFilters studentFilters)
    {
        return await data.StudentGroups.Where(x => x.Status == StudentGroupStatus.left).ToListAsync();
    }

    public async Task<List<StudentGroup>> GetGraduatedStudents(StudentFilters studentFilters)
    {
        return await data.StudentGroups.Where(x => x.Status == StudentGroupStatus.fineshed).ToListAsync();
    }

    public async Task<Student> GetStudentAsync(StudentFilters studentFilters, int id)
    {
        var res = await data.Students.FirstOrDefaultAsync(x => x.StudentId == id);
        return res??new();
    }

    public async Task<List<Student>> GetStudentsAsync(StudentFilters studentFilters)
    {
        return await data.Students.ToListAsync();
    }

    public async Task<List<StudentGroup>> GetStudentsWithGroupsAsync(StudentFilters studentFilters)
    {
        return null!;
    }

    public async Task<List<StudentGroup>> GetStudentsWithoutGroupsAsync(StudentFilters studentFilters)
    {
        return null!;
    }

    public async Task<int> GetTotalStudentsCountAsync(StudentFilters studentFilters)
    {
        return await data.Students.CountAsync();
    }


    public async Task<bool> UpdateStudentAsync(Student student)
    {
        var upd = await data.Students.FirstOrDefaultAsync(x => x.StudentId == student.StudentId);
        if(upd != null)
        {
            upd.Fullname = student.Fullname;
            upd.Email = student.Email;
            upd.Phone = student.Phone;
            upd.EnrollmentDate = student.EnrollmentDate;
        }
        var res = await data.SaveChangesAsync();
        return res > 0;
    }
}