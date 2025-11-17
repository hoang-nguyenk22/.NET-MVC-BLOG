using System;
using System.Collections.Generic;

namespace net_mvc.Models;

public partial class BlogBlog
{
    public long Id { get; set; }

    public string Title { get; set; } = null!;

    public DateTime Date { get; set; }

    public string Content { get; set; } = null!;

    public virtual ICollection<BlogAuthor> Authors { get; set; } = new List<BlogAuthor>();
}
