using Microsoft.EntityFrameworkCore;
using net_mvc.Models;
namespace net_mvc.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> dbContextOptions) : DbContext(dbContextOptions)
    {
        // public AppDbContext(DbContextOptions options) : base(options) { }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Blog> Blogs { get; set; }
        public DbSet<AuthorBlog> AuthorsBlogs { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Author>(entity =>
            {
                entity.ToTable("blog_author");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Email).HasColumnName("email");
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.Name).HasColumnName("name");
                entity.Property(e => e.Tel).HasColumnName("tel");
            });

            modelBuilder.Entity<Blog>(entity =>
            {
                entity.ToTable("blog_blog");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Title).HasColumnName("title");
                entity.Property(e => e.Content).HasColumnName("content");
                entity.Property(e => e.Date).HasColumnName("date");
            });

            modelBuilder.Entity<AuthorBlog>(entity =>
            {
                entity.ToTable("author_blog");

                entity.HasKey(e => new { e.AuthorId, e.BlogId });
                entity.Property(e => e.AuthorId).HasColumnName("author_id");
                entity.Property(e => e.BlogId).HasColumnName("blog_id");

                entity.HasOne(e => e.Author)
                    .WithMany(a => a.AuthorBlogs)
                    .HasForeignKey(e => e.AuthorId);
                entity.HasOne(e => e.Blog)
                    .WithMany(b => b.BlogAuthors)
                    .HasForeignKey(e => e.BlogId);
            });
        }
    }
}