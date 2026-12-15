using DemoProject.DTOs;
using DemoProject.Models;
using DemoProject.Repositories;
using DemoProject.Services;
using Moq;

namespace UnitTest.Services;

public class TodoServiceTests
{

    private readonly Mock<ITodoRepository> _mockRepository;
    private readonly ITodoService _todoService;
    
    public TodoServiceTests()
    {
        _mockRepository = new Mock<ITodoRepository>();
        _todoService = new TodoService(_mockRepository.Object);
    }

    [Fact]
    public async Task CreateAsync_ShouldCreateTodo_WithCorrectProperties()
    {

        // Arrange
        var todo = new Todo
        {
            Id = new Guid("d290f1ee-6c54-4b01-90e6-d701748f0851"),
            Title = "Sample Todo",
            Description = "Sample Todo Description",
            Priority = Priority.Medium,
            DueDate = DateTime.Parse("2026-06-24T16:48:05.2116982Z").AddDays(7),
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _mockRepository
            .Setup(repo => repo.CreateAsync(It.IsAny<Todo>()))
            .ReturnsAsync((Todo T) => todo);

        // Act
        var result = await _todoService.CreateAsync(new CreateTodoRequest
        {
            Title = "Sample Todo",
            Description = "Sample Todo Description",
            Priority = Priority.Medium,
            DueDate = DateTime.Parse("2026-06-24T16:48:05.2116982Z").AddDays(7)
        });


        // Assert
        Assert.NotNull(result);
        Assert.Equal(todo.Id, result.Id);
        Assert.Equal(todo.Title, result.Title);
        Assert.Equal(DateTime.Parse("2026-06-24T16:48:05.2116982Z").AddDays(7), result.DueDate);
    }

    [Theory]
    [InlineData("a111f1ee-6c54-4b01-90e6-d701748f0853")]
    [InlineData("d290f1ee-6c54-4b01-90e6-d701748f0852")]
    [InlineData("b222f1ee-6c54-4b01-90e6-d701748f0854")]
    [InlineData("c333f1ee-6c54-4b01-90e6-d701748f0855")]
    [InlineData("e444f1ee-6c54-4b01-90e6-d701748f0856")]
    public async Task GetByIdAsync_ShouldThrowKeyNotFoundException_WhenNotExists(string guidString)
    {

        // Arrange
        var id = new Guid(guidString);

        _mockRepository
            .Setup(repo => repo.GetByIdAsync(id))
            .ReturnsAsync((Todo?)null);


        // Act
        var act = () => _todoService.GetByIdAsync(id);

        // Assert
        var exception = Assert.ThrowsAsync<KeyNotFoundException>(() => act());
        Assert.Equal($"Todo with id {id} not found", exception.Result.Message);
    }
}