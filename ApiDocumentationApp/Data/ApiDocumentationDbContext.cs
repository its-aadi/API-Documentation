using System;
using System.Collections.Generic;
using ApiDocumentationApp.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace ApiDocumentationApp.Data;

public partial class ApiDocumentationDbContext : DbContext
{
    public ApiDocumentationDbContext()
    {
    }

    public ApiDocumentationDbContext(DbContextOptions<ApiDocumentationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AppConfiguration> AppConfigurations { get; set; }

    public virtual DbSet<ProjectConfiguration> ProjectConfigurations { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserProjectRight> UserProjectRights { get; set; }

    public virtual DbSet<RefreshToken> RefreshTokens { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Connection string is configured in Program.cs via DI; this path is for design-time (e.g. migrations)
        if (!optionsBuilder.IsConfigured)
        {
            // Will be set from configuration when running
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppConfiguration>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__AppConfi__3214EC0787F12D5C");

            entity.ToTable("AppConfiguration");

            entity.Property(e => e.FaviconPath).HasMaxLength(512);
            entity.Property(e => e.HeaderLogoPath).HasMaxLength(512);
            entity.Property(e => e.HideDeveloperTools).HasDefaultValue(true);
            entity.Property(e => e.Layout)
                .HasMaxLength(64)
                .HasDefaultValue("modern");
            entity.Property(e => e.MetaDescription).HasMaxLength(512);
            entity.Property(e => e.MetaTitle).HasMaxLength(256);
            entity.Property(e => e.PageTitle)
                .HasMaxLength(512)
                .HasDefaultValue("API Documentation");
            entity.Property(e => e.ProxyUrl).HasMaxLength(1024);
            entity.Property(e => e.RefreshOnScalarRequest).HasDefaultValue(true);
            entity.Property(e => e.ScalarRoute)
                .HasMaxLength(256)
                .HasDefaultValue("/api-docs");
            entity.Property(e => e.SpecsDirectory)
                .HasMaxLength(256)
                .HasDefaultValue("OpenApiSpecs");
            entity.Property(e => e.Theme)
                .HasMaxLength(64)
                .HasDefaultValue("default");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getutcdate())");
        });

        modelBuilder.Entity<ProjectConfiguration>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ProjectC__3214EC07B7268463");

            entity.ToTable("ProjectConfiguration");

            entity.HasIndex(e => e.Name, "IX_ProjectConfiguration_Name").IsUnique();

            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(128);
            entity.Property(e => e.OpenApiUrl).HasMaxLength(1024);
            entity.Property(e => e.SwaggerUiUrl).HasMaxLength(1024);
            entity.Property(e => e.Title).HasMaxLength(256);
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getutcdate())");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Users__3214EC07C1DE05D5");

            entity.HasIndex(e => e.UserName, "IX_Users_UserName").IsUnique();
            entity.HasIndex(e => e.EmailId, "IX_Users_EmailId").IsUnique().HasFilter("[EmailId] IS NOT NULL");

            entity.Property(e => e.CreatedOn).HasColumnName("CreatedAtUtc").HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.LastLoginUtc).HasColumnName("LastLoginAtUtc");
            entity.Property(e => e.UpdatedOn).HasColumnName("UpdatedAtUtc");
            entity.Property(e => e.EmailId).HasMaxLength(256);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PasswordHash).HasMaxLength(256);
            entity.Property(e => e.Role)
                .HasMaxLength(64)
                .HasDefaultValue("User");
            entity.Property(e => e.UserName).HasMaxLength(128);
        });

        modelBuilder.Entity<UserProjectRight>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__UserProj__3214EC0755522788");

            entity.HasIndex(e => new { e.UserId, e.ProjectId }, "UQ_UserProjectRights_UserId_ProjectId").IsUnique();

            entity.HasOne(d => d.Project).WithMany(p => p.UserProjectRights)
                .HasForeignKey(d => d.ProjectId)
                .HasConstraintName("FK_UserProjectRights_ProjectConfiguration");

            entity.HasOne(d => d.User).WithMany(p => p.UserProjectRights)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_UserProjectRights_Users");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getutcdate())");
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.ToTable("RefreshToken");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Token).HasMaxLength(256);
            entity.Property(e => e.CreatedOn).HasColumnName("CreatedAtUtc").HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsPersistent).HasDefaultValue(true);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.HasIndex(e => e.Token).IsUnique();
            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
