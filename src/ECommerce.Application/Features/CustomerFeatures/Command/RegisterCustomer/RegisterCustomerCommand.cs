using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.DTOs.Customers;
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

namespace ECommerce.Application.Features.CustomerFeatures.Command.RegisterCustomer
{
    public sealed record RegisterCustomerCommand(string Email, string FullName, bool IsVip) : IRequest<CustomerResponse>;

    public class RegisterCustomerCommandHandler : IRequestHandler<RegisterCustomerCommand, CustomerResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICustomerRepository _customerRepository;
        public RegisterCustomerCommandHandler(IUnitOfWork unit, ICustomerRepository customerRepository)
        {
            _unitOfWork = unit;
            _customerRepository = customerRepository;
        }
        public async Task<CustomerResponse> Handle(RegisterCustomerCommand request, CancellationToken cancellationToken)
        {
            if (await _customerRepository.ExistsByEmailAsync(request.Email, cancellationToken))
                throw new ValidationException($"Customer with email '{request.Email}' is already registered.");

            var customer = new Customer(request.FullName, request.Email, request.IsVip);
            await _customerRepository.AddAsync(customer, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return customer.ToResponse();
        }
    }
    public sealed class RegisterCustomerCommandValidator : AbstractValidator<RegisterCustomerCommand>
    {
        public RegisterCustomerCommandValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Full name is required.")
                .MaximumLength(100).WithMessage("Full name cannot exceed 100 characters.");
        }
    }
}
