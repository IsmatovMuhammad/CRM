using Application.DTOs.Mentor;
using Application.Responses;
using Domain.Filters;
using Domain.Models;

namespace Application.Interfaces;

public interface IMentorService
{
    Task<ApiResponse<bool>> AddMentor(MentorCreateDto mentor);
    Task<ApiResponse<bool>> DeleteMentor(int id);
    Task<ApiResponse<bool>> UpdateMentor(int id, MentorUpdateDto mentor);
    Task<ApiResponse<MentorResponseDto>> GetMentor(MentorFilter? mentorFilter, int id);
    Task<ApiResponse<List<MentorResponseDto>>> GetMentors(MentorFilter? mentorFilter);
    Task<ApiResponse<int>> GetTotalMentorsCount(MentorFilter? mentorFilter);
    Task<ApiResponse<MentorResponseDto>> GetMentorWithMostStudents(MentorFilter? mentorFilter);
    Task<ApiResponse<List<MentorResponseDto>>> GetMentorsWithMultipleCourses(MentorFilter? mentorFilter);
}
