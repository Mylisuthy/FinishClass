using EduTrack.Domain.Common;
using EduTrack.Domain.Enums;

namespace EduTrack.Domain.Entities;

public class Student : BaseEntity
{
    // Personal Info
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    
    // Identification
    public DocumentType DocumentType { get; set; }
    public string DocumentNumber { get; set; } = string.Empty;

    // Academic Info
    public DateTime EnrollmentDate { get; set; }
    public StudentStatus Status { get; set; }
    public Semester CurrentSemester { get; set; }
    
    // Foreign Key
    public int AcademicProgramId { get; set; }
    public AcademicProgram? AcademicProgram { get; set; }

    // Additional Tracking
    public string Observations { get; set; } = string.Empty;
    
    // Using a Computed Property for FullName for convenience
    public string FullName => $"{FirstName} {LastName}";
}
