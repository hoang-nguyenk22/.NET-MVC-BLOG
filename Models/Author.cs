using System.ComponentModel.DataAnnotations;

namespace net_mvc.Models;

public class Author
{
    public long Id { get; set; }

    public string? Name { get; set; }
    // public string? Lname { get; set; }
    [EmailAddress] public required string Email { get; set; }
    [Phone] public string? Tel { get; set; }
    public ICollection<AuthorBlog>? AuthorBlogs { get; set; }
}