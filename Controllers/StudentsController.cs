using Microsoft.AspNetCore.Mvc;

namespace StudentManagement.Controllers;

/// <summary>
/// MVC კონტროლერი. გვერდი მხოლოდ გარსს აბრუნებს; მონაცემებს Index view-ის JavaScript
/// (AJAX) იღებს Web API-დან: GET /api/students.
/// </summary>
public class StudentsController : Controller
{
    private const int PageSize = 6;

    public IActionResult Index()
    {
        ViewData["Title"] = "Students";
        ViewData["PageSize"] = PageSize;
        ViewData["ApiUrl"] = Url.Content("~/api/students");
        return View();
    }
}
