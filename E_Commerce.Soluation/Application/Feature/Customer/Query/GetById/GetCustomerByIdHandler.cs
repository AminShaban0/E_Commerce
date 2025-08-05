using Domain.Utilities.Enums;
using Infrastrucure.ResponseDto;
using Infrastrucure.UnitOfWork;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Feature.Customer.Query.GetById
{
    public class GetCustomerByIdHandler : IRequestHandler<GetCustomerByIdQuery, ResponseViewModel<GetCustomerByIdDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetCustomerByIdHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<ResponseViewModel<GetCustomerByIdDto>> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
        {
            var customer =  _unitOfWork
            .Repository<Domain.Models.Customer>()
            .GetById(request.Id);

            if (customer == null)
            {
                return new FailureResponseViewModel<GetCustomerByIdDto>(
                    StatusEnum.NotFound,
                    "Customer not found"
                );
            }

            var dto = new GetCustomerByIdDto
            {
                Id = customer.Id,
                Name = customer.Name,
                Email = customer.Email,
                Phone = customer.Phone
            };

            return new SucessResponseViewModel<GetCustomerByIdDto>(dto, "Customer retrieved successfully");

        }
    }
}
