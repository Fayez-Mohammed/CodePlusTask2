using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Interfaces.Repositories;
using ECommerce.Application.Interfaces.Services;
using ECommerce.Domain.Entities;
using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Command.UpgradeVip
{
    public sealed record UpdateProductAsyncCommand(int id, string name, string sku, decimal price, int stockQuantity) : IRequest;
    public class UpdateProductAsyncHandler : IRequestHandler<UpdateProductAsyncCommand>
    {
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;
        public UpdateProductAsyncHandler(IProductRepository productRepository, IUnitOfWork unitOfWork)
        {
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task Handle(UpdateProductAsyncCommand request, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetByIdAsync(request.id, cancellationToken)
           ?? throw new NotFoundException(nameof(Product), request.id);

            product.UpdateDetails(request.name, request.sku, request.price);
            _productRepository.Update(product);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        public class UpdateProductAsyncCommandValidator : AbstractValidator<UpdateProductAsyncCommand>
        {
            public UpdateProductAsyncCommandValidator()
            {
                RuleFor(x => x.id).GreaterThan(0).WithMessage("Id must be greater than 0.");
            }
        }
    }
}
