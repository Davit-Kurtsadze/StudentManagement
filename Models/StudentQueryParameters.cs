namespace StudentManagement.Models;

/// <summary>ფილტრაციის, დახარისხებისა და პაგინაციის პარამეტრები.</summary>
public class StudentQueryParameters
{
    public const int MaxPageSize = 100;

    /// <summary>ძებნა სახელსა და გვარზე.</summary>
    public string? Filter { get; set; }

    /// <summary>
    /// დახარისხების ველი: firstName, lastName, birthDate, id, parentName, city, grade.
    /// სურვილისამებრ შეიძლება დაემატოს "_desc" (მაგ. birthDate_desc).
    /// </summary>
    public string? OrderBy { get; set; }

    /// <summary>asc (ზრდადობით) ან desc (კლებადობით).</summary>
    public string? Direction { get; set; }

    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 6;
}
