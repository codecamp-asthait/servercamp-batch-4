using learning_entity_framework.Entities;
using Microsoft.EntityFrameworkCore;

namespace learning_entity_framework;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) {}

    public DbSet<User> Users => Set<User>();
    public DbSet<Todo> Todos => Set<Todo>();
    public DbSet<Test1> Test1 => Set<Test1>();
    public DbSet<Test2> Test2 => Set<Test2>();
    public DbSet<Test3> Test3 => Set<Test3>();
}