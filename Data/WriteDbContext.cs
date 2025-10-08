using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NewsSite.Models;

namespace NewsSite.Data;

public class WriteDbContext : IdentityDbContext<IdentityUser>
{
    public WriteDbContext(DbContextOptions<WriteDbContext> options) 
        : base(options) { }

    public DbSet<News> News => Set<News>();
}