using System.Data.SqlTypes;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
// using Microsoft.EntityFrameworkCore;
// using net_mvc.Data;
using net_mvc.Models;
using net_mvc.Services;

namespace net_mvc.Controllers;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
[Route("authors")]
public class AuthorController(BlogService blogService) : Controller
{
    private readonly BlogService blogService = blogService;

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetAuthorAsync(long id)
    {
        // return Json(new
        // {
        //     author = await blogService.GetAuthorAsync(id),
        //     blogs = await blogService.GetBlogbyAuthorAsync(id)
        // });
        try
        {
            return View("~/Views/Author/author.cshtml", new
            {
                author = await blogService.GetAuthorAsync(id) ?? throw new SqlNullValueException(),
                blogs = await blogService.GetBlogbyAuthorAsync(id)
            });
        }
        catch(SqlNullValueException) { return NotFound("Author Not Found"); }
    }
    [HttpGet("search")]
    public async Task<IActionResult> GetAuthorAsync(Author author, int? count, int page = 1, int limit = 1)
    {
        return View("~/Views/Author/AuthorResults.cshtml", new
        {
            authors = blogService.GetAuthorAsync(author, page - 1, limit),
            count = count.HasValue ? count : await blogService.CountAuthorAsync(author)
        });
    }
}