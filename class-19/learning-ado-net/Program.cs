using learning_ado_net;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

var connectionString = "Host=localhost;Port=5432;Username=postgres;Password=postgres;Database=codecampdb";
var npgsqlConnection = new NpgsqlConnection(connectionString);

var app = builder.Build();

app.MapGet("/todos", async () =>
{
    var todoService = new TodoService();
    await todoService.AddTodoAsync("First Todo", npgsqlConnection);
});

app.Run();
