namespace EduTrack.Domain.Enums;

public enum StudentStatus
{
    Active = 1,
    Inactive = 2,
    Graduated = 3,
    Suspended = 4
}

public enum DocumentType
{
    CC = 1, // Cedula de Ciudadania
    TI = 2, // Tarjeta de Identidad
    CE = 3, // Cedula de Extranjeria
    Passport = 4
}

public enum Modality
{
    Presencial = 1,
    Virtual = 2,
    Hibrido = 3
}

public enum Semester
{
    First = 1,
    Second = 2,
    Third = 3,
    Fourth = 4,
    Fifth = 5,
    Sixth = 6,
    Seventh = 7,
    Eighth = 8,
    Ninth = 9,
    Tenth = 10
}
