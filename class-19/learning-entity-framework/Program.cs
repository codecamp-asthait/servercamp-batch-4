using learning_entity_framework;
using learning_entity_framework.Entities;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var connectionString = "Host=localhost;Port=5432;Username=postgres;Password=postgres;Database=codecamp_db";

builder.Services.AddDbContext<ApplicationDbContext>(
    options => options.UseNpgsql(connectionString));

var app = builder.Build();

app.MapGet("/users", (ApplicationDbContext dbContext) =>
{
    var initialEntries = dbContext.ChangeTracker.Entries()
        .Select(e => new
        {
            EntityName = e.Entity.GetType().Name,
            State = e.State.ToString()
        });

    Console.WriteLine();
    Console.WriteLine($"initialEntries");
    foreach (var entry in initialEntries)
    {
        Console.WriteLine($"Entity: {entry.EntityName}");
        Console.WriteLine($"State: {entry.State}");
        Console.WriteLine("--------------------------------------------");
    }

    var user = dbContext.Users.AsNoTracking().FirstOrDefault();

    var entriesAfterFetchingUser = dbContext.ChangeTracker.Entries()
    .Select(e => new
    {
        EntityName = e.Entity.GetType().Name,
        State = e.State.ToString()
    });

    Console.WriteLine();
    Console.WriteLine($"entriesAfterFetchingUser");
    foreach (var entry in entriesAfterFetchingUser)
    {
        Console.WriteLine($"Entity: {entry.EntityName}");
        Console.WriteLine($"State: {entry.State}");
        Console.WriteLine("--------------------------------------------");
    }

    // user.Name = "Maruf";

    var entriesAfterUpdatingUser = dbContext.ChangeTracker.Entries()
        .Select(e => new
        {
            EntityName = e.Entity.GetType().Name,
            State = e.State.ToString()
        });

    Console.WriteLine();
    Console.WriteLine($"entriesAfterUpdatingUser");
    foreach (var entry in entriesAfterUpdatingUser)
    {
        Console.WriteLine($"Entity: {entry.EntityName}");
        Console.WriteLine($"State: {entry.State}");
        Console.WriteLine("--------------------------------------------");
    }

    dbContext.SaveChanges();

    var entriesAfterSaveAsync = dbContext.ChangeTracker.Entries()
    .Select(e => new
    {
        EntityName = e.Entity.GetType().Name,
        State = e.State.ToString()
    });

    Console.WriteLine();
    Console.WriteLine($"entriesAfterSaveAsync");
    foreach (var entry in entriesAfterSaveAsync)
    {
        Console.WriteLine($"Entity: {entry.EntityName}");
        Console.WriteLine($"State: {entry.State}");
        Console.WriteLine("--------------------------------------------");
    }

    // var newUser1 = new User { Name = "John Doe 1", Email = "test@gmail.com" };
    // var newUser2 = new User { Name = "John Doe 2", Email = "test@gmail.com" };

    // dbContext.Users.Add(newUser1);
    // dbContext.Users.Add(newUser2);

    // dbContext.SaveChanges();
    // return Results.Ok("Ok");

});

app.Run();

// DbContext
// Change Tracker
// Migration
// Model/Enitty

//  With Ado .NET
//  Manual Table creation
//  Write Raw SQL Queries

// Entity
// Table creation
// Write LINQ Queries -> Sql Queries
// Introduce Model/Entity | Plain class -> Database Table
// Migration


// ApplicationDbContext -> DbSet<User> -> Migration -> Database Table -> Read/Update -> Change Tracker
// Migration -> Generate, Remove, Database Update, Database Down (Update a specific migration)