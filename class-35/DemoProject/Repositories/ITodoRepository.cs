using DemoProject.Models;
using DemoProject.DTOs;

namespace DemoProject.Repositories;

public interface ITodoRepository
{
    Task<IEnumerable<Todo>> GetAllAsync(TodoFilter filter);
    Task<IEnumerable<Todo>> SearchAsync(string query);
    Task<Todo?> GetByIdAsync(Guid id);
    Task<Todo> CreateAsync(Todo todo);
    Task<IEnumerable<Todo>> CreateBulkAsync(IEnumerable<Todo> todos);
    Task<Todo> UpdateAsync(Todo todo);
    Task DeleteAsync(Guid id);
    Task DeleteBulkAsync(IEnumerable<Guid> ids);
    Task<int> ArchiveOverdueTodosAsync();
}
