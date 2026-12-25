using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.Models;

namespace StudentManagement.Repositories;

public class StudentRepository : Repository<Student>, IStudentRepository
{
    public StudentRepository(AppDbContext context) : base(context) { }

    public async Task<PagedResult<Student>> GetPagedAsync(StudentQueryParameters p, CancellationToken ct = default)
    {
        var pageNumber = Math.Max(1, p.PageNumber);
        var pageSize = Math.Clamp(p.PageSize, 1, StudentQueryParameters.MaxPageSize);

        IQueryable<Student> query = Context.Students.AsNoTracking();

        query = ApplyFilter(query, p.Filter);
        query = ApplyOrdering(query, p.OrderBy, p.Direction);

        var total = await query.CountAsync(ct);
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<Student>
        {
            Items = items,
            TotalCount = total,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    /// <summary>
    /// ფილტრი სახელსა და გვარზე. ძებნის ტექსტი იყოფა სიტყვებად და თითოეული სიტყვა
    /// უნდა ემთხვეოდეს სახელს ან გვარს (მაგ. "sam wil" ჰპოულობს "Samanta William"-ს).
    /// </summary>
    private static IQueryable<Student> ApplyFilter(IQueryable<Student> query, string? filter)
    {
        if (string.IsNullOrWhiteSpace(filter)) return query;

        var terms = filter.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        foreach (var term in terms)
        {
            var pattern = $"%{EscapeLike(term)}%";
            query = query.Where(s =>
                EF.Functions.Like(s.FirstName, pattern, "\\") ||
                EF.Functions.Like(s.LastName, pattern, "\\"));
        }
        return query;
    }

    private static IQueryable<Student> ApplyOrdering(IQueryable<Student> query, string? orderBy, string? direction)
    {
        var key = (orderBy ?? string.Empty).Trim();
        var desc = string.Equals(direction, "desc", StringComparison.OrdinalIgnoreCase);

        // მხარდაჭერილია ასევე სუფიქსი: orderBy=birthDate_desc
        if (key.EndsWith("_desc", StringComparison.OrdinalIgnoreCase))
        {
            desc = true;
            key = key[..^5];
        }
        else if (key.EndsWith("_asc", StringComparison.OrdinalIgnoreCase))
        {
            desc = false;
            key = key[..^4];
        }

        IOrderedQueryable<Student> ordered = key.ToLowerInvariant() switch
        {
            "firstname" or "name" => Order(query, s => s.FirstName, desc).ThenByDirection(s => s.LastName, desc),
            "lastname" => Order(query, s => s.LastName, desc).ThenByDirection(s => s.FirstName, desc),
            "birthdate" or "date" => Order(query, s => s.BirthDate, desc),
            "parentname" => Order(query, s => s.ParentName, desc),
            "city" => Order(query, s => s.City, desc),
            "grade" => Order(query, s => s.Grade, desc),
            _ => Order(query, s => s.Id, desc && key.Equals("id", StringComparison.OrdinalIgnoreCase))
        };

        // Id-ით მეორადი დახარისხება — პაგინაცია სტაბილური რომ იყოს
        return ordered.ThenBy(s => s.Id);
    }

    private static IOrderedQueryable<Student> Order<TKey>(
        IQueryable<Student> q, Expression<Func<Student, TKey>> selector, bool desc)
        => desc ? q.OrderByDescending(selector) : q.OrderBy(selector);

    private static string EscapeLike(string value)
        => value.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
}

internal static class OrderedQueryableExtensions
{
    public static IOrderedQueryable<T> ThenByDirection<T, TKey>(
        this IOrderedQueryable<T> q, Expression<Func<T, TKey>> selector, bool desc)
        => desc ? q.ThenByDescending(selector) : q.ThenBy(selector);
}
