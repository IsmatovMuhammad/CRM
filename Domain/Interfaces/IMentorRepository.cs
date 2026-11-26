using System.Net;
using Domain.Filters;
using Domain.Models;

namespace Domain.Interfaces;

public interface IMentorRepository
{
    Task<bool> AddMentor(Mentor mentor);
    Task<bool> DeleteMentor(int id);
    Task<bool> UpdateMentor(Mentor mentor);
    Task<Mentor> GetMentor(MentorFilter mentorFilter, int id);
    Task<List<Mentor>> GetMentors(MentorFilter mentorFilter);
    Task<int> GetTotalMentorsCount(MentorFilter mentorFilter);
    Task<Mentor> GetMentorWithMostStudents(MentorFilter mentorFilter);
    Task<List<Mentor>> GetMentorsWithMultipleCourses(MentorFilter mentorFilter);
}
