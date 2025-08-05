using Application.Feature.Orders.Validation;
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

namespace Application.Feature.Orders.Command.Post
{
    public class PostOrderHandler : IRequestHandler<PostOrderCommand, ResponseViewModel<string>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public PostOrderHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<ResponseViewModel<string>> Handle(PostOrderCommand request, CancellationToken cancellationToken)
        {
            var validator = new PostOrderCommandValidator();
            var validation = validator.Validate(request);

            if (!validation.IsValid)
                return new FailureResponseViewModel<string>(StatusEnum.Failed, JsonSerializer.Serialize(validation.Errors.Select(n => n.ErrorMessage).ToList()));

            var customer = _unitOfWork.Repository<Domain.Models.Customer>().GetById(request.CustomerId);
            if (customer == null)
                return new FailureResponseViewModel<string>(StatusEnum.NotFound, "Customer not found");

            var productIds = request.ProductIds.Select(p => p.ProductId).ToList();

            var products = _unitOfWork.Repository<Product>()
                .Get(p => productIds.Contains(p.Id)).ToList();

            if (products.Count != productIds.Count)
                return new FailureResponseViewModel<string>(StatusEnum.Failed, "Some products not found");

            foreach (var item in request.ProductIds)
            {
                var product = products.First(p => p.Id == item.ProductId);
                if (product.Stock < item.Stock)
                    return new FailureResponseViewModel<string>(StatusEnum.Failed, $"Product {product.Name} has insufficient stock.");
            }

            double totalPrice = request.ProductIds.Sum(item =>
            {
                var product = products.FirstOrDefault(p => p.Id == item.ProductId);
                return product.Price * item.Stock;
            });

            var order = new Order
            {
                CustomerId = request.CustomerId,
                OrderDate = DateTime.UtcNow,
                Status = Status.Pending,
                TotalPrice = totalPrice,
                Products = request.ProductIds.Select(item => new OrderProduct
                {
                    ProductId = item.ProductId,
                    ProductCount = item.Stock,

                }).ToList()
            };

            _unitOfWork.Repository<Order>().Add(order);

            await _unitOfWork.CompleteAsync();

            return new SucessResponseViewModel<string>(
                data: order.Id.ToString(),
                message: "Order created successfully"
            );


            
        }
    }
}
