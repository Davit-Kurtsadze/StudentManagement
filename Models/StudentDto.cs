using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Models;

/// <summary>API-დან დაბრუნებული სტუდენტის მონაცემები.</summary>
public class StudentDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}".Trim();
    public DateTime BirthDate { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? ParentName { get; set; }
    public string? City { get; set; }
    public string? Grade { get; set; }

    public static StudentDto FromEntity(Student s) => new()
    {
        Id = s.Id,
        FirstName = s.FirstName,
        LastName = s.LastName,
        BirthDate = s.BirthDate,
        Email = s.Email,
        PhoneNumber = s.PhoneNumber,
        ParentName = s.ParentName,
        City = s.City,
        Grade = s.Grade
    };
}

/// <summary>სტუდენტის შექმნის / განახლების მოთხოვნა.</summary>
public class StudentRequest
{
    [Required, MaxLength(100)] public string FirstName { get; set; } = string.Empty;
    [Required, MaxLength(100)] public string LastName { get; set; } = string.Empty;
    [Required] public DateTime BirthDate { get; set; }
    [Required, EmailAddress, MaxLength(200)] public string Email { get; set; } = string.Empty;
    [Required, MaxLength(30)] public string PhoneNumber { get; set; } = string.Empty;
    [MaxLength(150)] public string? ParentName { get; set; }
    [MaxLength(100)] public string? City { get; set; }
    [MaxLength(20)] public string? Grade { get; set; }

    public void ApplyTo(Student s)
    {
        s.FirstName = FirstName;
        s.LastName = LastName;
        s.BirthDate = BirthDate;
        s.Email = Email;
        s.PhoneNumber = PhoneNumber;
        s.ParentName = ParentName;
        s.City = City;
        s.Grade = Grade;
    }
}
