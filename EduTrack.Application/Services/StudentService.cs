using EduTrack.Application.DTOs;
using EduTrack.Application.Interfaces;
using EduTrack.Domain.Entities;
using EduTrack.Domain.Enums;
using EduTrack.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace EduTrack.Application.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _studentRepository;
    private readonly IAcademicProgramRepository _programRepository;
    private readonly IEmailService _emailService;
    private readonly IConfiguration _configuration;

    public StudentService(
        IStudentRepository studentRepository, 
        IAcademicProgramRepository programRepository,
        IEmailService emailService,
        IConfiguration configuration)
    {
        _studentRepository = studentRepository;
        _programRepository = programRepository;
        _emailService = emailService;
        _configuration = configuration;
    }

    public async Task<IEnumerable<AcademicProgram>> GetProgramsAsync()
    {
        return await _programRepository.GetAllAsync();
    }

    public async Task<Student?> GetProfileAsync(int studentId)
    {
        return await _studentRepository.GetByIdAsync(studentId);
    }

    public async Task<string> LoginAsync(StudentLoginDto dto)
    {
        var student = await _studentRepository.GetByEmailAsync(dto.Email);
        
        // Simple authentication: Document match. In production, use hashed passwords.
        if (student == null || student.DocumentNumber != dto.DocumentNumber)
        {
            throw new UnauthorizedAccessException("Invalid credentials");
        }
        
        if (student.Status != StudentStatus.Active && student.Status != StudentStatus.Graduated) // Allow graduated? Maybe.
        {
            // Maybe handle status checks
        }

        // Generate JWT
        return GenerateJwtToken(student);
    }

    public async Task<Student> RegisterAsync(StudentRegisterDto dto)
    {
        // Check if exists
        var existing = await _studentRepository.GetByEmailAsync(dto.Email);
        if (existing != null)
            throw new InvalidOperationException("Email already pending or registered.");

        var student = new Student
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            DocumentNumber = dto.DocumentNumber,
            DocumentType = dto.DocumentType,
            AcademicProgramId = dto.ProgramId,
            Status = StudentStatus.Active,
            EnrollmentDate = DateTime.UtcNow,
            // Defaults
            CurrentSemester = Semester.First,
            DateOfBirth = DateTime.UtcNow // Should come from DTO in real app
        };

        await _studentRepository.AddAsync(student);

        // Send Email
        await _emailService.SendEmailAsync(
            dto.Email, 
            "Welcome to EduTrack", 
            $"<h1>Welcome {dto.FirstName}!</h1><p>You have been successfully registered.</p>");

        return student;
    }

    private string GenerateJwtToken(Student student)
    {
        var jwtSettings = _configuration.GetSection("Jwt");
        var key = Encoding.UTF8.GetBytes(jwtSettings["Key"] ?? "super_secret_key_123456789_at_least_32_chars");

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, student.Id.ToString()), // Subject is ID
            new Claim(JwtRegisteredClaimNames.Email, student.Email),
            new Claim("role", "Student")
        };

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256)
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
