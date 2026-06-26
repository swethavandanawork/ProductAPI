using FluentValidation;
using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Validators
{
    public class ItemValidator : AbstractValidator<CreateItemDto>
    {
        public ItemValidator()
        {
            RuleFor(x => x.ProductId)
                .GreaterThan(0);

            RuleFor(x => x.Quantity)
                .GreaterThan(0);
        }
    }
}
