using FluentValidation;
using PocketStore.Application.DTOs;
using PocketStore.Domain.Entities;

namespace PocketStore.Application.Validators;

/// <summary>Validates <see cref="RegisterRequest"/>.</summary>
public sealed class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    /// <summary>Initializes the rules.</summary>
    public RegisterRequestValidator()
    {
        RuleFor(r => r.Email).ValidEmail();
        RuleFor(r => r.Password).StrongPassword();
        RuleFor(r => r.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(r => r.LastName).NotEmpty().MaximumLength(100);
    }
}

/// <summary>Validates <see cref="RegisterVendorRequest"/>.</summary>
public sealed class RegisterVendorRequestValidator : AbstractValidator<RegisterVendorRequest>
{
    /// <summary>Initializes the rules.</summary>
    public RegisterVendorRequestValidator()
    {
        RuleFor(r => r.Email).ValidEmail();
        RuleFor(r => r.Password).StrongPassword();
        RuleFor(r => r.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(r => r.LastName).NotEmpty().MaximumLength(100);
        RuleFor(r => r.StoreName).NotEmpty().MaximumLength(Vendor.StoreNameMaxLength);
        RuleFor(r => r.StoreDescription).NotEmpty().MaximumLength(Vendor.DescriptionMaxLength);
        RuleFor(r => r.LogoUrl).MaximumLength(Vendor.UrlMaxLength);
    }
}

/// <summary>Validates <see cref="LoginRequest"/>.</summary>
public sealed class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    /// <summary>Initializes the rules.</summary>
    public LoginRequestValidator()
    {
        RuleFor(r => r.Email).NotEmpty().MaximumLength(CommonRules.EmailMaxLength);
        RuleFor(r => r.Password).NotEmpty().MaximumLength(CommonRules.PasswordMaxLength);
    }
}

/// <summary>Validates <see cref="UpdateProfileRequest"/>.</summary>
public sealed class UpdateProfileRequestValidator : AbstractValidator<UpdateProfileRequest>
{
    /// <summary>Initializes the rules.</summary>
    public UpdateProfileRequestValidator()
    {
        RuleFor(r => r.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(r => r.LastName).NotEmpty().MaximumLength(100);
    }
}

/// <summary>Validates <see cref="AddressRequest"/>.</summary>
public sealed class AddressRequestValidator : AbstractValidator<AddressRequest>
{
    /// <summary>Initializes the rules.</summary>
    public AddressRequestValidator()
    {
        RuleFor(r => r.FullName).NotEmpty().MaximumLength(Domain.ValueObjects.ShippingAddress.ShortMaxLength);
        RuleFor(r => r.Phone).NotEmpty().MaximumLength(Domain.ValueObjects.ShippingAddress.ShortMaxLength);
        RuleFor(r => r.Line1).NotEmpty().MaximumLength(Domain.ValueObjects.ShippingAddress.LineMaxLength);
        RuleFor(r => r.Line2).MaximumLength(Domain.ValueObjects.ShippingAddress.LineMaxLength);
        RuleFor(r => r.City).NotEmpty().MaximumLength(Domain.ValueObjects.ShippingAddress.ShortMaxLength);
        RuleFor(r => r.Province).NotEmpty().MaximumLength(Domain.ValueObjects.ShippingAddress.ShortMaxLength);
        RuleFor(r => r.PostalCode).MaximumLength(Domain.ValueObjects.ShippingAddress.PostalCodeMaxLength);
        RuleFor(r => r.Country).Matches("^[A-Za-z]{2}$").When(r => !string.IsNullOrEmpty(r.Country));
    }
}
