using Application.Feature.Customer.Command.Post;
using FluentValidation;
using Infrastrucure.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Feature.Customer.Validation
{
    public class PostCustomerCommandValidator : AbstractValidator<PostCustomerCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public PostCustomerCommandValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid email format");

            RuleFor(request => request)
                .Must(CheckEmail).WithMessage("Email already exists");
        }

        private bool CheckEmail(PostCustomerCommand request)
        {
            return !_unitOfWork.Repository<Domain.Models.Customer>()
                .GetAll().Any(n => n.Email == request.Email);
        }
    }
}
