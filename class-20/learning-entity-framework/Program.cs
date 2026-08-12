using learning_entity_framework;
using learning_entity_framework.Entities;
using learning_entity_framework.Inceptors;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var connectionString = "Host=localhost;Port=5432;Username=postgres;Password=postgres;Database=codecamp_db";

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseNpgsql(connectionString)
        .UseLazyLoadingProxies()
        .AddInterceptors(
            new SaveChangesTimingInterceptor(),
            new QueryLoggingInterceptor());
});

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

app.MapPost("/one-to-one", (ApplicationDbContext dbContext) =>
{
    var user = new User
    {
        Name = "John Doe 1",
        Email = "john.doe1@example.com",
        UserProfile = new UserProfile
        {
            Address = "123 Main St of John Doe 1",
        }
    };

    var user1 = new User
    {
        Name = "John Doe 2",
        Email = "john.doe2@example.com",
        UserProfile = new UserProfile
        {
            Address = "123 Main St of John Doe 2",
        }
    };

    var user2 = new User
    {
        Name = "John Doe 3",
        Email = "john.doe3@example.com",
        UserProfile = new UserProfile
        {
            Address = "123 Main St of John Doe 3",
        }
    };

    dbContext.Users.Add(user);
    dbContext.Users.Add(user1);
    dbContext.Users.Add(user2);
    dbContext.SaveChanges();

    return Results.Ok("User created successfully");
});

app.MapGet("/users-with-profiles", (ApplicationDbContext dbContext) =>
{
    var userswithProfile = dbContext
        .Users
        .Include(u => u.UserProfile)
        .ToList();

    return Results.Ok(userswithProfile);
});

app.MapGet("/profile", (ApplicationDbContext dbContext) =>
{
    var userProfile = dbContext
        .UserProfiles
        .Include(up => up.User)
        .FirstOrDefault();

    return Results.Ok(new
    {
        UserProfileId = userProfile.Id,
        Address = userProfile.Address,
        UserId = userProfile.UserId,
        UserName = userProfile.User.Name,
        UserEmail = userProfile.User.Email
    });
});


app.MapGet("/one-to-many", (ApplicationDbContext dbContext) =>
{
    var user = dbContext.Users.FirstOrDefault(u => u.Id == Guid.Parse("019fe72e-f40a-76b3-8ae4-8dc01673c2bd"));
    if(user == null)
    {
        return Results.NotFound("User not found");
    }

    var order = new Order
    {
        Total = 1000,
        UserId = user.Id
    };

    var order1 = new Order
    {
        Total = 1500,
        UserId = user.Id
    };

    var order2 = new Order
    {
        Total = 1800,
        UserId = user.Id
    };

    dbContext.Orders.AddRange(order, order1, order2);
    dbContext.SaveChanges();

    return Results.Ok("Order created successfully");
});

app.MapGet("/user-orders", (ApplicationDbContext dbContext) =>
{
    var userWithOrders = dbContext.Users
        .Include(u => u.Orders)
        .FirstOrDefault(u => u.Id == Guid.Parse("019fe72e-f40a-76b3-8ae4-8dc01673c2bd"));

    if (userWithOrders == null)
    {
        return Results.NotFound("User not found");
    }

    var orders = userWithOrders.Orders.Select(o => new
    {
        OrderId = o.Id,
        Total = o.Total
    });

    return Results.Ok(new
    {
        UserId = userWithOrders.Id,
        UserName = userWithOrders.Name,
        Orders = orders
    });
});


app.MapPost("/one-to-many", async (ApplicationDbContext dbContext) =>
{
    var student = new Student
    {
        Name = "John Doe",
    };

    var course = new Course
    {
        Title = "Introduction to C#",
    };

    var enrollment = new Enrollment
    {
        Student = student,
        Course = course,
        EnrollmentAt = DateTime.UtcNow
    };

    dbContext.Enrollments.Add(enrollment);
    await dbContext.SaveChangesAsync();

    return Results.Ok("Enrollment created successfully");
});

app.MapGet("/explicit-loading", (ApplicationDbContext dbContext) =>
{
    var student = dbContext.Students.FirstOrDefault();

    dbContext.Entry(student).Collection(s => s.Enrollments).Load();

    return Results.Ok(new
    {
        StudentId = student.Id,
        StudentName = student.Name,
        Enrollments = student.Enrollments.Select(e => new
        {
            CourseId = e.CourseId,
            EnrollmentAt = e.EnrollmentAt
        })
    });
});

app.MapGet("/lazy-loading", (ApplicationDbContext dbContext) =>
{
    var student = dbContext.Students.FirstOrDefault();
    var enrollments = student.Enrollments;

    return Results.Ok(new
    {
        StudentId = student.Id,
        StudentName = student.Name,
        Enrollments = enrollments.Select(e => new
        {
            CourseId = e.CourseId,
            EnrollmentAt = e.EnrollmentAt
        })
    });
});

app.MapPost("/user", (ApplicationDbContext dbContext) =>
{
    var user = new User
    {
        Name = "John Doe 4",
        Email = "john.doe4@example.com",
        UserProfile = new UserProfile
        {
            Address = "123 Main St of John Doe 4",
        }
    };

    dbContext.Users.Add(user);
    dbContext.SaveChanges();

    return Results.Ok("User created successfully");
});

app.MapGet("/user", async (ApplicationDbContext dbContext) =>
{
    var user = await dbContext.Users.FirstOrDefaultAsync();
    return Results.Ok(new
    { 
        UserId = user.Id,
        UserName = user.Name,
        UserEmail = user.Email
    });
});


app.Run();

// Last Class:
// EF Configuration
// DbContext
// Change Tracker
// Entity/Model
// DbSet
// Migrations

// Today:
// Attributes
// Fluent API
// Relations
// Interceptors
// Lazy Loading, Exclicit Loading, Eager Loading

// save changes -> save changes interceptor -> change tracker -> query -> query interceptor