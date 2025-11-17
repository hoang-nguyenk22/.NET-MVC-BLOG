using System.Data;
using Microsoft.AspNetCore.Mvc;
// using Microsoft.EntityFrameworkCore;
// using net_mvc.Data;
using net_mvc.Models;
using net_mvc.Services;

namespace net_mvc.Controllers;

[Route("blogs")]
public class BlogController(BlogService blogService) : Controller
{
    private readonly BlogService blogService = blogService;

    [HttpGet("{id}")]
    public async Task<IActionResult> GetBlogAsync(long id)
    {
        // return Json(new
        // {
        //     blog = await blogService.GetBlogAsync(id),
        //     authors = await blogService.GetAuthorbyBlogAsync(id)
        // });
        try
        {
            return View("~/Views/Blog/Blog.cshtml", new
            {
                blog = await blogService.GetBlogAsync(id) ?? throw new NoNullAllowedException(),
                authors = await blogService.GetAuthorbyBlogAsync(id)
            });
        }
        catch (NoNullAllowedException)
        {
            return NotFound("Blog Not Found");
        }
    }
    [HttpGet("search")]
    public async Task<IActionResult> GetBlogAsync(BlogSearch blog, int? count, int page = 1, int limit = 1)
    {
        return View("~/Views/Blog/BlogResult.cshtml", new
        {
            blogs = await blogService.GetBlogAsync(blog, page - 1, limit),
            count = count.HasValue ? count : await blogService.CountBlogAsync(blog),
            page, limit
        });
    }
    [HttpGet("search_page")]
    public IActionResult Search() { return View("~/Views/Blog/SearchBlog.cshtml"); }
}