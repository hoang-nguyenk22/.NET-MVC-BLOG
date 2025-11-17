using Microsoft.EntityFrameworkCore;
using net_mvc.Data;
using net_mvc.Models;
// using Npgsql;

namespace net_mvc.Services;

public interface IBlogService
{
    public Task<Author> GetAuthorAsync(long id);
    public Task<List<Author>> GetAuthorAsync(Author author, int offset, int limit);
    public Task<List<Author>> GetAuthorbyBlogAsync(long id);
    public Task<int> CountAuthorAsync(Author author);

    public Task<Blog> GetBlogAsync(long id);
    public Task<List<Blog>> GetBlogAsync(BlogSearch blog, int offset, int limit);
    public Task<List<Blog>> GetBlogbyAuthorAsync(long id);
    public Task<int> CountBlogAsync(BlogSearch blog);
}
public class BlogService(AppDbContext appDb) : IBlogService
{
    private readonly AppDbContext appDb = appDb;
    public async Task<Author> GetAuthorAsync(long id) { return await appDb.Authors.FindAsync(id); }
    public async Task<Author> GetAuthorAsync(string email) { return await appDb.Authors.FirstOrDefaultAsync(a => a.Email == email); }
    public async Task<List<Author>> GetAuthorAsync(Author author, int offset, int limit)
    {
        return await appDb.Authors.Where(a =>
            EF.Functions.ILike(a.Email, $"%{author.Email}%") &&
            EF.Functions.ILike(a.Tel, $"%{author.Tel}%") &&
            EF.Functions.ILike(a.Name, $"%{author.Email}%")
        ).Skip(offset * limit)
         .Take(limit)
         .ToListAsync();
    }
    public async Task<int> CountAuthorAsync(Author author)
    {
        return await appDb.Authors.CountAsync(a =>
            EF.Functions.ILike(a.Email, $"%{author.Email}%") &&
            EF.Functions.ILike(a.Tel, $"%{author.Tel}%") &&
            EF.Functions.ILike(a.Name, $"%{author.Name}%")
        );
    }
    public async Task<List<Author>> GetAuthorbyBlogAsync(long id)
    {
        return await appDb.AuthorsBlogs.Where(r => r.BlogId == id)
            .Select(e => e.Author)
            .ToListAsync();
    }
    public async Task<Author> GetCreateAuthorAsync(Author author)
    {
        return await GetAuthorAsync(author.Email)
            ?? await CreateAuthorAsync(author);
    }
    public async Task<Author> CreateAuthorAsync(Author author)
    {
        await appDb.Authors.AddAsync(author);
        await appDb.SaveChangesAsync();
        return author;
    }
    public async Task<Author> GetCreateAuthorAsync(string email, string? name, string? tel)
    {
        var author = new Author
        {
            Name = name,
            Email = email,
            Tel = tel
        };
        return await GetCreateAuthorAsync(author);
    }

    public async Task<Blog> GetBlogAsync(long id) { return await appDb.Blogs.FindAsync(id); }
    public async Task<List<Blog>> GetBlogAsync(BlogSearch blog, int offset, int limit)
    {
        return await appDb.Blogs.Where(b =>
            (blog.FromDate == null || blog.FromDate <= b.Date && b.Date <= blog.GetToDateDefault()) &&
            (blog.Title == null || EF.Functions.ILike(b.Title, $"%{blog.Title}%")) &&
            (blog.Content == null || EF.Functions.ILike(b.Content, $"%{blog.Content}%"))
        ).Skip(offset * limit)
         .Take(limit)
         .ToListAsync();
    }
    public async Task<int> CountBlogAsync(BlogSearch blog)
    {
        return await appDb.Blogs.CountAsync(b =>
            (blog.FromDate == null || blog.FromDate <= b.Date && b.Date <= blog.GetToDateDefault()) &&
            EF.Functions.ILike(b.Title, $"%{blog.Title}%") &&
            EF.Functions.ILike(b.Content, $"%{blog.Content}%")
        );
    }
    public async Task<List<Blog>> GetBlogbyAuthorAsync(long id)
    {
        return await appDb.AuthorsBlogs.Where(e => e.AuthorId == id)
            .Select(e => e.Blog)
            .ToListAsync();
    }
    public async Task<Blog> CreateBlog(Blog blog, List<Author> authors)
    {
        await appDb.Blogs.AddAsync(blog);
        await appDb.SaveChangesAsync();
        authors.ForEach(async author =>
        {
            await appDb.AuthorsBlogs.AddAsync(new AuthorBlog
            {
                AuthorId = author.Id,
                BlogId = blog.Id
            });
        });
        await appDb.SaveChangesAsync();
        return blog;
    }
}