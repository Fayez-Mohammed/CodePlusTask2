using ECommerce.Application.DTOs.Products;
using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Application.Mappings;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Features.ProductFeatures.Query.GetAllProducts
{
    public sealed record GetAllProductsAsyncQuery() : IRequest<IReadOnlyList<ProductResponse>>;
    public class GetAllProductsAsyncQueryHandler : IRequestHandler<GetAllProductsAsyncQuery, IReadOnlyList<ProductResponse>>
    {
        private readonly IProductRepository _productRepository;
        public GetAllProductsAsyncQueryHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<IReadOnlyList<ProductResponse>> Handle(GetAllProductsAsyncQuery request, CancellationToken cancellationToken)
        {
            var products = await _productRepository.GetAllAsync(cancellationToken);
            return products.ToResponseList();
        }
    }
}
