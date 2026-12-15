using FluentValidation;
using learning_validation_mediatr.Models;
using learning_validation_mediatr.Stores;
using MediatR;

namespace learning_validation_mediatr.Features.Products.Commands;

public record CreateProductCommand(string Name, decimal Price) : IRequest<Product>;

public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("(FluentValidation) Name is required")
            .MaximumLength(10).WithMessage("(FluentValidation) Name cannot exceed 10 characters");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("(FluentValidation) Price must be greater than 0");
    }
}

public class CreateProductHandler : IRequestHandler<CreateProductCommand, Product>
{
    private readonly IProductStore _store;

    public CreateProductHandler(IProductStore store)
    {
        _store = store;
    }

    public Task<Product> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = new Product
        {
            Name = request.Name,
            Price = request.Price
        };

        var created = _store.Add(product);
        return Task.FromResult(created);
    }
}