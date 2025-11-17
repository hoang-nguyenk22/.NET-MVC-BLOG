using System;
using System.Collections.Generic;

namespace net_mvc.Models;

public partial class BlogAuthor
{
    public long Id { get; set; }

    public string? Name { get; set; }

    public string? Tel { get; set; }

    public string Email { get; set; } = null!;

    public virtual ICollection<BlogBlog> Blogs { get; set; } = new List<BlogBlog>();
}
