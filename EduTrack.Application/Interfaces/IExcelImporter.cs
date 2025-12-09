using EduTrack.Domain.Entities;

namespace EduTrack.Application.Interfaces;

public interface IExcelImporter
{
    Task<List<Student>> ImportStudentsFromExcelAsync(Stream fileStream);
}
