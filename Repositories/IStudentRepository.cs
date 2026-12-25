using StudentManagement.Models;

namespace StudentManagement.Repositories;

public interface IStudentRepository : IRepository<Student>
{
    /// <summary>აბრუნებს გაფილტრულ, დახარისხებულ და დაპაგინებულ სტუდენტებს.</summary>
    Task<PagedResult<Student>> GetPagedAsync(StudentQueryParameters parameters, CancellationToken ct = default);
}
