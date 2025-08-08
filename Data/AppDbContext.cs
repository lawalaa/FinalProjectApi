using Microsoft.EntityFrameworkCore;
using FinalProjectApi.Models;

namespace FinalProjectApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<TeamMember> TeamMembers => Set<TeamMember>();
    public DbSet<Hobby> Hobbies => Set<Hobby>();
    public DbSet<Breakfast> Breakfasts => Set<Breakfast>();
    public DbSet<Pet> Pets => Set<Pet>();
}
