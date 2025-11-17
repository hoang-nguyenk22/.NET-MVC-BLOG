using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using net_mvc.Models;

namespace net_mvc.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<BlogAuthor> BlogAuthors { get; set; }

    public virtual DbSet<BlogBlog> BlogBlogs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=host.docker.internal;Port=5433;Username=hoang;Password=mizuki;Database=mydb");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BlogAuthor>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("blog_author_pkey");

            entity.ToTable("blog_author");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Email).HasColumnName("email");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasColumnName("name");
            entity.Property(e => e.Tel)
                .HasMaxLength(15)
                .HasColumnName("tel");

            entity.HasMany(d => d.Blogs).WithMany(p => p.Authors)
                .UsingEntity<Dictionary<string, object>>(
                    "AuthorBlog",
                    r => r.HasOne<BlogBlog>().WithMany()
                        .HasForeignKey("BlogId")
                        .HasConstraintName("author_blog_blog_id_fkey"),
                    l => l.HasOne<BlogAuthor>().WithMany()
                        .HasForeignKey("AuthorId")
                        .HasConstraintName("author_blog_author_id_fkey"),
                    j =>
                    {
                        j.HasKey("AuthorId", "BlogId").HasName("author_blog_pkey");
                        j.ToTable("author_blog");
                        j.IndexerProperty<long>("AuthorId").HasColumnName("author_id");
                        j.IndexerProperty<long>("BlogId").HasColumnName("blog_id");
                    });
        });

        modelBuilder.Entity<BlogBlog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("blog_blog_pkey");

            entity.ToTable("blog_blog");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Content).HasColumnName("content");
            entity.Property(e => e.Date).HasColumnName("date");
            entity.Property(e => e.Title)
                .HasMaxLength(30)
                .HasColumnName("title");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
