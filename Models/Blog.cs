namespace net_mvc.Models;

public class Blog
{
    public long Id { get; set; }
    public required string Title { get; set; }
    public required string Content { get; set; }
    public DateTimeOffset Date { get; set; }
    public ICollection<AuthorBlog>? BlogAuthors { get; set; }
}
public class BlogSearch
{
    public string? Title { get; set; }
    public string? Content { get; set; }
    public DateTimeOffset? FromDate { get; set; }
    public DateTimeOffset? ToDate { get; set; }
    public DateTimeOffset GetToDateDefault() { return ToDate is null ? DateTimeOffset.UtcNow : ToDate.Value; }
}