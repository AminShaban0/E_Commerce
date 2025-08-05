using Domain.Models;
using Domain.Utilities.Enums;
using Infrastrucure.ResponseDto;
using Infrastrucure.UnitOfWork;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Feature.Customer.Query.GetAll
{
    public class GetAllCustomerHandler : IRequestHandler<GetAllCustomerQuery, ResponseViewModel<List<GetAllCustomerDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllCustomerHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ResponseViewModel<List<GetAllCustomerDto>>> Handle(GetAllCustomerQuery request, CancellationToken cancellationToken)
        {
            var Customers = _unitOfWork.Repository<Domain.Models.Customer>().GetAll().Select(x => new GetAllCustomerDto
            {
                Id = x.Id,
                Name = x.Name,
                Email = x.Email,
                Phone = x.Phone,

            }).ToList();
            if (!Customers.Any())
            {
                return new FailureResponseViewModel<List<GetAllCustomerDto>>(StatusEnum.NotFound, "Not Found Data");
            }

            return new SucessResponseViewModel<List<GetAllCustomerDto>>(Customers, "Data retrieved successfully");
            
        }
    }
}
