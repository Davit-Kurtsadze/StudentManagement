using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Models;

/// <summary>სტუდენტის მონაცემთა ბაზის მოდელი.</summary>
public class Student
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    public DateTime BirthDate { get; set; }

    [Required, EmailAddress, MaxLength(200)]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(30)]
    public string PhoneNumber { get; set; } = string.Empty;

    // დამატებითი ველები Figma-ს ცხრილის სვეტებისთვის (Parent Name, City, Grade)
    [MaxLength(150)]
    public string? ParentName { get; set; }

    [MaxLength(100)]
    public string? City { get; set; }

    [MaxLength(20)]
    public string? Grade { get; set; }
}
