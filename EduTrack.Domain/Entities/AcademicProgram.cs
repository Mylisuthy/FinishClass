using EduTrack.Domain.Common;

namespace EduTrack.Domain.Entities;

public class AcademicProgram : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int DurationSemesters { get; set; }
    public string Modality { get; set; } = string.Empty; // Presencial, Virtual

    // Navigation Prop
    public ICollection<Student> Students { get; set; } = new List<Student>();
}
