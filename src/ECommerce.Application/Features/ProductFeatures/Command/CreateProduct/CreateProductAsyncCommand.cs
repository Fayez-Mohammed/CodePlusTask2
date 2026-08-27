using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.DTOs.Customers;
using ECommerce.Application.DTOs.Products;
using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Application.Interfaces.Services;
using ECommerce.Application.Mappings;
using ECommerce.Domain.Entities;
using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Features.ProductFeatures.Command.CreateProduct
{
    public sealed record CreateProductAsyncCommand(string Name, string SKU, decimal Price, int StockQuantity) : IRequest<ProductResponse>;

    public class CreateProductAsyncHandler : IRequestHandler<CreateProductAsyncCommand, ProductResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IProductRepository _productRepository;
        public CreateProductAsyncHandler(IUnitOfWork unit, IProductRepository productRepository)
        {
            _unitOfWork = unit;
            _productRepository = productRepository;
        }
        public async Task<ProductResponse> Handle(CreateProductAsyncCommand request, CancellationToken cancellationToken)
        {
            if (await _productRepository.ExistsBySkuAsync(request.SKU, cancellationToken))
                throw new ValidationException($"Product with SKU '{request.SKU}' already exists             .");

            var product = new Product(request.Name, request.SKU, request.Price, request.StockQuantity);
            await _productRepository.AddAsync(product, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return product.ToResponse();
        }
    }
    public sealed class CreateProductAsyncCommandValidator : AbstractValidator<CreateProductAsyncCommand>
    {
        public CreateProductAsyncCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Product name is required.")
                .MaximumLength(100).WithMessage("Product name cannot exceed 100 characters.");
            RuleFor(x => x.SKU)
                .NotEmpty().WithMessage("Product SKU is required.")
                .MaximumLength(50).WithMessage("Product SKU cannot exceed 50 characters.");
            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Product price must be a positive value.");
            RuleFor(x => x.StockQuantity)
                .GreaterThanOrEqualTo(0).WithMessage("Product stock quantity must be a non-negative value.");
        }
    }
}
