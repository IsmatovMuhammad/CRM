using Domain.Filter;
using Domain.Models;

namespace Domain.Interfaces;

public interface ICourseRepository
{
    Task<bool> AddCourseAsync(Course course);
    Task<bool> DeleteCourseAsync(int id);
    Task<bool> UpdateCourseAsync(Course course);
    Task<Course> GetCourseAsync(CourseFilter courseFilter, int id);
    Task<List<Course>> GetCoursesAsync(CourseFilter courseFilter);
    Task<int> GetTotalCoursesCountAsync(CourseFilter courseFilter);
    Task<int> GetStudentsPerCourse(CourseFilter courseFilter);
    Task<int> GetLeastPopularCourses(CourseFilter courseFilter);
    Task<List<Course>> GetTopThreeCourses(CourseFilter courseFilter);
}