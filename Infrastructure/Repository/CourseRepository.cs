using System.Runtime.InteropServices;
using Dapper;
using Domain.Filter;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class CourseRepository(DataBase dataBase) : ICourseRepository
{
    private DataBase data = dataBase;
    public async Task<bool> AddCourseAsync(Course course)
    {
        data.Courses.Add(course);
        var res = await data.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> DeleteCourseAsync(int id)
    {
        var del = await data.Courses.FirstOrDefaultAsync(x => x.CourseId == id);
        if(del != null)
        {
            data.Courses.Remove(del);
        }
        var res = await data.SaveChangesAsync();
        return res > 0;
    }

    public async Task<Course> GetCourseAsync(CourseFilter courseFilter, int id)
    {
        var res = await data.Courses.FirstOrDefaultAsync(x => x.CourseId == id);
        return res??new();
    }

    public async Task<List<Course>> GetCoursesAsync(CourseFilter courseFilter)
    {
        return await data.Courses.ToListAsync();
    }

    public async Task<int> GetLeastPopularCourses(CourseFilter courseFilter)
    {
        return await data.Courses.OrderBy(c => c.Title.Count()).
        Select(c => c.CourseId).FirstOrDefaultAsync();
    }


    public async Task<int> GetStudentsPerCourse(CourseFilter courseFilter)
    {
        return await data.Courses.CountAsync();
    }

    public async Task<List<Course>> GetTopThreeCourses(CourseFilter courseFilter)
    {
        return await data.Courses.Include(x => x.Students)
        .OrderByDescending(x => x.Students!.Count()).Take(3).ToListAsync();
    }

    public async Task<int> GetTotalCoursesCountAsync(CourseFilter courseFilter)
    {
        return await data.Courses.CountAsync();
    }


    public async Task<bool> UpdateCourseAsync(Course course)
    {
        var upd = await data.Courses.FirstOrDefaultAsync(x => x.CourseId == course.CourseId);
        if(upd != null)
        {
            upd.Title = course.Title;
            upd.Description = course.Description;
            upd.DurationWeeks = course.DurationWeeks;
        }
        var res = await data.SaveChangesAsync();
        return res > 0;
    }
}
