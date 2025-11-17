namespace net_mvc.Models;

public class AuthorBlog
{
    public long AuthorId { get; set; }
    public long BlogId { get; set; }
    public Author? Author { get; set; }
    public Blog? Blog { get; set; }
}