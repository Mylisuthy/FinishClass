using EduTrack.Domain.Entities;

namespace EduTrack.Application.Interfaces;

public interface IPdfService
{
    byte[] GenerateStudentAcademicPdf(Student student);
}
