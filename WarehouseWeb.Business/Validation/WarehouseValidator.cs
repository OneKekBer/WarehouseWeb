using FluentValidation;
using WarehouseWeb.Business.Dto;

namespace WarehouseWeb.Business.Validation;

public class WarehouseValidator : AbstractValidator<CreateWarehouseRequest>
{
    public WarehouseValidator()
    {
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.Address).Length(10, 200).NotEmpty();
    }
}