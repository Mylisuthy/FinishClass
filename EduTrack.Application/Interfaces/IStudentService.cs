using EduTrack.Application.DTOs;
using EduTrack.Domain.Entities;

namespace EduTrack.Application.Interfaces;

public interface IStudentService
{
    Task<Student> RegisterAsync(StudentRegisterDto dto);
    Task<string> LoginAsync(StudentLoginDto dto); // Returns JWT
    Task<Student?> GetProfileAsync(int studentId);
    Task<IEnumerable<AcademicProgram>> GetProgramsAsync();
}
