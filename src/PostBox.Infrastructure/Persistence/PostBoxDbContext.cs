using System;
using Microsoft.EntityFrameworkCore;
using PostBox.Application.Entities;

namespace PostBox.Infrastructure.Persistence;

public class PostBoxDbContext : DbContext
{
    public PostBoxDbContext(DbContextOptions<PostBoxDbContext> options)
        : base(options) { }

    public DbSet<IntegrationEvent> IntegrationEvents => Set<IntegrationEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PostBoxDbContext).Assembly);
    }
}
