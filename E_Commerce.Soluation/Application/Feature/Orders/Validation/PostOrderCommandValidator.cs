using Application.Feature.Orders.Command.Post;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Feature.Orders.Validation
{
    public class PostOrderCommandValidator : AbstractValidator<PostOrderCommand>
    {
        public PostOrderCommandValidator()
        {
            RuleFor(x => x.CustomerId)
             .NotEmpty().WithMessage("CustomerId is required");

            RuleFor(x => x.ProductIds)
                .NotEmpty().WithMessage("At least one product must be selected");

            RuleForEach(x => x.ProductIds).ChildRules(product =>
            {
                product.RuleFor(p => p.ProductId)
                       .NotEmpty().WithMessage("ProductId is required");

                product.RuleFor(p => p.Stock)
                       .GreaterThan(0).WithMessage("Stock must be greater than zero");
            });
        }
    }
}
