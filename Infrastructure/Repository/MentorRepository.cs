using System.Runtime.InteropServices;
using Dapper;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class MentorRepository(DataBase dataBase) : IMentorRepository
{
    private DataBase data = dataBase;
    public async Task<bool> AddMentor(Mentor mentor)
    {
        data.Mentors.Add(mentor);
        var res = await data.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> DeleteMentor(int id)
    {
        var del = await data.Mentors.FirstOrDefaultAsync(x => x.MentorId == id);
        if(del != null)
        {
            data.Mentors.Remove(del);
        }
        var res = await data.SaveChangesAsync();
        return res > 0;
    }

    public async Task<Mentor> GetMentor(MentorFilter mentorFilter, int id)
    {
        var res = await data.Mentors.FirstOrDefaultAsync(x => x.MentorId == id);
        return res??new();
    }

    public async Task<List<Mentor>> GetMentors(MentorFilter mentorFilter)
    {
        return await data.Mentors.ToListAsync();   
    }

    public async Task<List<Mentor>> GetMentorsWithMultipleCourses(MentorFilter mentorFilter)
    {
        return null!;
    }


    public async Task<Mentor> GetMentorWithMostStudents(MentorFilter mentorFilter)
    {
        return null!;
    }


    public async Task<int> GetTotalMentorsCount(MentorFilter mentorFilter)
    {
        return await data.Mentors.CountAsync();
    }


    public async Task<bool> UpdateMentor(Mentor mentor)
    {
        var upd = await data.Mentors.FirstOrDefaultAsync(x => x.MentorId == mentor.MentorId);
        if(upd != null)
        {
            upd.FullName = mentor.FullName;
            upd.Email = mentor.Email;
            upd.Phone = mentor.Phone;
            upd.Specialization = mentor.Specialization;
        }
        var res = await data.SaveChangesAsync();
        return res > 0;
    }
}
