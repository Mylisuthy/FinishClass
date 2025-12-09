using EduTrack.Domain.Entities;
using EduTrack.Domain.Interfaces;
using EduTrack.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EduTrack.Infrastructure.Repositories;

public class StudentRepository : Repository<Student>, IStudentRepository
{
    public StudentRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Student?> GetByEmailAsync(string email)
    {
        return await _context.Students
            .Include(s => s.AcademicProgram)
            .FirstOrDefaultAsync(s => s.Email == email);
    }

    public async Task<IEnumerable<Student>> GetByProgramAsync(int programId)
    {
        return await _context.Students
            .Include(s => s.AcademicProgram)
            .Where(s => s.AcademicProgramId == programId)
            .ToListAsync();
    }
    
    // Override GetById to include navigation properties if needed
    public override async Task<Student?> GetByIdAsync(int id)
    {
         return await _context.Students
            .Include(s => s.AcademicProgram)
            .FirstOrDefaultAsync(s => s.Id == id);
    }
    
    // Override GetAll to include navigation
    public override async Task<IEnumerable<Student>> GetAllAsync()
    {
        return await _context.Students
            .Include(s => s.AcademicProgram)
            .ToListAsync();
    }
}

public class AcademicProgramRepository : Repository<AcademicProgram>, IAcademicProgramRepository
{
    public AcademicProgramRepository(ApplicationDbContext context) : base(context)
    {
    }
}
