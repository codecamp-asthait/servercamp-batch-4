using FluentValidation;
using learning_validation_mediatr.Dtos;

namespace learning_validation_mediatr.Validators;

public class CreateProductRequestValidator : AbstractValidator<CreateProductRequest>
{
    public CreateProductRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("(FluentValidation) Name is required")
            .MaximumLength(10).WithMessage("(FluentValidation) Name cannot exceed 100 characters");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("(FluentValidation) Price must be greater than 0");
    }
}