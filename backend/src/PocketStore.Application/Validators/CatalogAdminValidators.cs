using FluentValidation;
using PocketStore.Application.DTOs;
using PocketStore.Domain.Entities;

namespace PocketStore.Application.Validators;

/// <summary>Validates <see cref="VariantRequest"/>.</summary>
public sealed class VariantRequestValidator : AbstractValidator<VariantRequest>
{
    /// <summary>Initializes the rules.</summary>
    public VariantRequestValidator()
    {
        RuleFor(r => r.Sku).NotEmpty().MaximumLength(ProductVariant.SkuMaxLength).Matches("^[A-Za-z0-9_-]+$");
        RuleFor(r => r.Size).MaximumLength(ProductVariant.OptionMaxLength);
        RuleFor(r => r.Color).MaximumLength(ProductVariant.OptionMaxLength);
        RuleFor(r => r.Model).MaximumLength(ProductVariant.OptionMaxLength);
        RuleFor(r => r.Price).MoneyAmount().GreaterThan(0);
        RuleFor(r => r.Stock).InclusiveBetween(0, 1_000_000);
    }
}

/// <summary>Validates <see cref="UpdateVariantRequest"/>.</summary>
public sealed class UpdateVariantRequestValidator : AbstractValidator<UpdateVariantRequest>
{
    /// <summary>Initializes the rules.</summary>
    public UpdateVariantRequestValidator()
    {
        RuleFor(r => r.Size).MaximumLength(ProductVariant.OptionMaxLength);
        RuleFor(r => r.Color).MaximumLength(ProductVariant.OptionMaxLength);
        RuleFor(r => r.Model).MaximumLength(ProductVariant.OptionMaxLength);
        RuleFor(r => r.Price).MoneyAmount().GreaterThan(0);
    }
}

/// <summary>Validates <see cref="UpdateStockRequest"/>.</summary>
public sealed class UpdateStockRequestValidator : AbstractValidator<UpdateStockRequest>
{
    /// <summary>Initializes the rules.</summary>
    public UpdateStockRequestValidator() => RuleFor(r => r.Stock).InclusiveBetween(0, 1_000_000);
}

/// <summary>Validates <see cref="ProductImageRequest"/>; the host allowlist is checked by the image service.</summary>
public sealed class ProductImageRequestValidator : AbstractValidator<ProductImageRequest>
{
    /// <summary>Initializes the rules.</summary>
    public ProductImageRequestValidator()
    {
        RuleFor(r => r.Url).NotEmpty().MaximumLength(ProductImage.UrlMaxLength);
        RuleFor(r => r.AltText).NotEmpty().MaximumLength(ProductImage.AltTextMaxLength);
    }
}

/// <summary>Validates <see cref="ProductSpecificationDto"/>.</summary>
public sealed class ProductSpecificationValidator : AbstractValidator<ProductSpecificationDto>
{
    /// <summary>Initializes the rules.</summary>
    public ProductSpecificationValidator()
    {
        RuleFor(r => r.Key).NotEmpty().MaximumLength(ProductSpecification.KeyMaxLength);
        RuleFor(r => r.Value).NotEmpty().MaximumLength(ProductSpecification.ValueMaxLength);
    }
}

/// <summary>Validates <see cref="CreateProductRequest"/>.</summary>
public sealed class CreateProductRequestValidator : AbstractValidator<CreateProductRequest>
{
    /// <summary>Initializes the rules.</summary>
    public CreateProductRequestValidator()
    {
        RuleFor(r => r.CategoryId).NotEmpty();
        RuleFor(r => r.Name).NotEmpty().MaximumLength(Product.NameMaxLength);
        RuleFor(r => r.Description).NotEmpty().MaximumLength(Product.DescriptionMaxLength);
        RuleFor(r => r.Brand).NotEmpty().MaximumLength(Product.BrandMaxLength);
        RuleFor(r => r.FirstVariant).NotNull().SetValidator(new VariantRequestValidator());
        RuleFor(r => r.Images).Must(i => i is null || i.Count <= 10).WithMessage("At most 10 images.");
        RuleForEach(r => r.Images).SetValidator(new ProductImageRequestValidator());
        RuleFor(r => r.Specifications).Must(s => s is null || s.Count <= 30).WithMessage("At most 30 specifications.");
        RuleForEach(r => r.Specifications).SetValidator(new ProductSpecificationValidator());
    }
}

/// <summary>Validates <see cref="UpdateProductRequest"/>.</summary>
public sealed class UpdateProductRequestValidator : AbstractValidator<UpdateProductRequest>
{
    /// <summary>Initializes the rules.</summary>
    public UpdateProductRequestValidator()
    {
        RuleFor(r => r.CategoryId).NotEmpty();
        RuleFor(r => r.Name).NotEmpty().MaximumLength(Product.NameMaxLength);
        RuleFor(r => r.Description).NotEmpty().MaximumLength(Product.DescriptionMaxLength);
        RuleFor(r => r.Brand).NotEmpty().MaximumLength(Product.BrandMaxLength);
    }
}

/// <summary>Validates <see cref="ReplaceSpecificationsRequest"/>.</summary>
public sealed class ReplaceSpecificationsRequestValidator : AbstractValidator<ReplaceSpecificationsRequest>
{
    /// <summary>Initializes the rules.</summary>
    public ReplaceSpecificationsRequestValidator()
    {
        RuleFor(r => r.Specifications).NotNull().Must(s => s.Count <= 30).WithMessage("At most 30 specifications.");
        RuleForEach(r => r.Specifications).SetValidator(new ProductSpecificationValidator());
    }
}

/// <summary>Validates <see cref="VendorOrderListRequest"/>.</summary>
public sealed class VendorOrderListRequestValidator : AbstractValidator<VendorOrderListRequest>
{
    /// <summary>Initializes the rules.</summary>
    public VendorOrderListRequestValidator()
    {
        RuleFor(r => r.Status).IsInEnum();
        RuleFor(r => r.Page).ValidPage();
        RuleFor(r => r.PageSize).ValidPageSize();
    }
}

/// <summary>Validates <see cref="ChangeVendorOrderStatusRequest"/>.</summary>
public sealed class ChangeVendorOrderStatusRequestValidator : AbstractValidator<ChangeVendorOrderStatusRequest>
{
    /// <summary>Initializes the rules.</summary>
    public ChangeVendorOrderStatusRequestValidator()
    {
        RuleFor(r => r.Status).IsInEnum();
        RuleFor(r => r.Note).MaximumLength(VendorOrder.NoteMaxLength);
    }
}

/// <summary>Validates <see cref="VendorListRequest"/>.</summary>
public sealed class VendorListRequestValidator : AbstractValidator<VendorListRequest>
{
    /// <summary>Initializes the rules.</summary>
    public VendorListRequestValidator()
    {
        RuleFor(r => r.Status).IsInEnum();
        RuleFor(r => r.Page).ValidPage();
        RuleFor(r => r.PageSize).ValidPageSize();
    }
}

/// <summary>Validates <see cref="CategoryRequest"/>.</summary>
public sealed class CategoryRequestValidator : AbstractValidator<CategoryRequest>
{
    /// <summary>Initializes the rules.</summary>
    public CategoryRequestValidator()
    {
        RuleFor(r => r.Name).NotEmpty().MaximumLength(Category.NameMaxLength);
        RuleFor(r => r.SortOrder).InclusiveBetween(0, 10_000);
    }
}

/// <summary>Validates <see cref="CouponRequest"/>.</summary>
public sealed class CouponRequestValidator : AbstractValidator<CouponRequest>
{
    /// <summary>Initializes the rules.</summary>
    public CouponRequestValidator()
    {
        RuleFor(r => r.Code).NotEmpty().Matches("^[A-Za-z0-9_-]{3,32}$");
        RuleFor(r => r.Type).IsInEnum();
        RuleFor(r => r.Value).MoneyAmount().GreaterThan(0);
        RuleFor(r => r.Value).LessThanOrEqualTo(100).When(r => r.Type == Domain.Enums.CouponType.Percentage);
        RuleFor(r => r.MinOrderAmount!.Value).MoneyAmount().When(r => r.MinOrderAmount is not null).WithName("MinOrderAmount");
        RuleFor(r => r.ExpiresAt).GreaterThan(r => r.StartsAt);
        RuleFor(r => r.UsageLimit).GreaterThan(0).When(r => r.UsageLimit is not null);
    }
}

/// <summary>Validates <see cref="StoreSettingsDto"/> updates.</summary>
public sealed class StoreSettingsValidator : AbstractValidator<StoreSettingsDto>
{
    /// <summary>Initializes the rules.</summary>
    public StoreSettingsValidator()
    {
        RuleFor(r => r.TaxRate).GreaterThanOrEqualTo(0).LessThan(1).PrecisionScale(5, 4, true);
        RuleFor(r => r.ShippingFeePerVendor).MoneyAmount();
        RuleFor(r => r.FreeShippingThreshold).MoneyAmount();
        RuleFor(r => r.UsdToDopRate).GreaterThan(0).LessThan(100_000m).PrecisionScale(18, 4, true);
    }
}
