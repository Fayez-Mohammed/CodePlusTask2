using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.DTOs.Customers;
using ECommerce.Application.DTOs.Products;
using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Application.Mappings;
using ECommerce.Domain.Entities;
using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Features.ProductFeatures.Query.GetProductById
{
    public sealed record GetProductByIdAsyncQuery(int Id) : IRequest<ProductResponse>;
    public class GetProductByIdAsyncHandler : IRequestHandler<GetProductByIdAsyncQuery, ProductResponse>
    {
        private readonly IProductRepository _productRepository;
        public GetProductByIdAsyncHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<ProductResponse> Handle(GetProductByIdAsyncQuery request, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetByIdAsync(request.Id, cancellationToken)
           ?? throw new NotFoundException(nameof(Product), request.Id);

            return product.ToResponse();
        }
        public class GetProductByIdAsyncValidator : AbstractValidator<GetProductByIdAsyncQuery>
        {
            public GetProductByIdAsyncValidator()
            {
                RuleFor(x => x.Id).GreaterThan(0).WithMessage("Product Id must be greater than 0.");
            }
        }
    }

}
