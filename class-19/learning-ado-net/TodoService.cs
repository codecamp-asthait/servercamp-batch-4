using Npgsql;

namespace learning_ado_net;

public class TodoService
{
    public async Task AddTodoAsync(string title, NpgsqlConnection connection)
    {
        await connection.OpenAsync();
        var query = "INSERT INTO todos (title) VALUES (@title)";
        using var command = new NpgsqlCommand(query, connection);
        command.Parameters.AddWithValue("@title", title);

        await command.ExecuteNonQueryAsync();
        await connection.CloseAsync();
    }
}