using EduTrack.Domain.Entities;

namespace EduTrack.Domain.Interfaces;

public interface IStudentRepository : IRepository<Student>
{
    Task<Student?> GetByEmailAsync(string email);
    Task<IEnumerable<Student>> GetByProgramAsync(int programId);
}

public interface IAcademicProgramRepository : IRepository<AcademicProgram>
{
    // Add specific methods if needed, e.g. GetByNameAsync
}
