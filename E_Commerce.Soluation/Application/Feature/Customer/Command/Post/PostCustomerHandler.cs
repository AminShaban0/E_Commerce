using Application.Feature.Customer.Validation;
using Domain.Models;
using Domain.Utilities.Enums;
using Infrastrucure.ResponseDto;
using Infrastrucure.UnitOfWork;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Application.Feature.Customer.Command.Post
{
    public class PostCustomerHandler : IRequestHandler<PostCustomerCommand, ResponseViewModel<string>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public PostCustomerHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<ResponseViewModel<string>> Handle(PostCustomerCommand request, CancellationToken cancellationToken)
        {
            var validator = new PostCustomerCommandValidator(_unitOfWork);
            var validation = validator.Validate(request);

            if (!validation.IsValid)
                return new FailureResponseViewModel<string>(StatusEnum.Failed, JsonSerializer.Serialize(validation.Errors.Select(n => n.ErrorMessage).ToList()));

            var customer = new Domain.Models.Customer
            {
                Name = request.Name,
                Email = request.Email,
                Phone = request.Phone
            };

            _unitOfWork.Repository<Domain.Models.Customer>().Add(customer);
            await _unitOfWork.CompleteAsync();

            return new SucessResponseViewModel<string>(
                data: $"Id : {customer.Id.ToString()}" ,
                message: "Customer created successfully"
            );
            
        }
    }
}
