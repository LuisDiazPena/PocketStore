using FluentValidation;
using PocketStore.Application.DTOs;
using PocketStore.Domain.Entities;

namespace PocketStore.Application.Validators;

/// <summary>Validates <see cref="CreateReviewRequest"/>.</summary>
public sealed class CreateReviewRequestValidator : AbstractValidator<CreateReviewRequest>
{
    /// <summary>Initializes the rules.</summary>
    public CreateReviewRequestValidator()
    {
        RuleFor(r => r.Rating).InclusiveBetween(Review.MinRating, Review.MaxRating);
        RuleFor(r => r.Title).NotEmpty().MaximumLength(Review.TitleMaxLength);
        RuleFor(r => r.Body).NotEmpty().MaximumLength(Review.BodyMaxLength);
    }
}

/// <summary>Validates <see cref="ReviewListRequest"/>.</summary>
public sealed class ReviewListRequestValidator : AbstractValidator<ReviewListRequest>
{
    /// <summary>Initializes the rules.</summary>
    public ReviewListRequestValidator()
    {
        RuleFor(r => r.Status).IsInEnum();
        RuleFor(r => r.Page).ValidPage();
        RuleFor(r => r.PageSize).ValidPageSize();
    }
}
