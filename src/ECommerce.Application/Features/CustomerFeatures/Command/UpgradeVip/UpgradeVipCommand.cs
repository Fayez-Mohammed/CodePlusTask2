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

namespace ECommerce.Application.Features.CustomerFeatures.Command.UpgradeVip
{
    public sealed record UpgradeVipCommand(int CustomerId) : IRequest;
    public class UpgradeVipCommandHandler : IRequestHandler<UpgradeVipCommand>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IUnitOfWork _unitOfWork;
        public UpgradeVipCommandHandler(ICustomerRepository customerRepository, IUnitOfWork unitOfWork)
        {
            _customerRepository = customerRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task Handle(UpgradeVipCommand request, CancellationToken cancellationToken)
        {
            var customer = await _customerRepository.GetByIdAsync(request.CustomerId, cancellationToken)
           ?? throw new NotFoundException(nameof(Customer), request.CustomerId);

            customer.UpgradeToVip();
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        public class UpgradeVipCommandValidator : AbstractValidator<UpgradeVipCommand>
        {
            public UpgradeVipCommandValidator()
            {
                RuleFor(x => x.CustomerId).GreaterThan(0).WithMessage("CustomerId must be greater than 0.");
            }
        }
    }
}
