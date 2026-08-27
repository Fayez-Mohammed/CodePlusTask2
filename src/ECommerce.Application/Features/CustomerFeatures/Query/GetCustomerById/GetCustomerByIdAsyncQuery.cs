using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.DTOs.Customers;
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

namespace ECommerce.Application.Features.CustomerFeatures.Query.GetCustomerById
{
    public sealed record GetCustomerByIdAsyncQuery(int Id) : IRequest<CustomerResponse>;
    public class GetCustomerByIdAsyncQueryHandler : IRequestHandler<GetCustomerByIdAsyncQuery, CustomerResponse>
    {
        private readonly ICustomerRepository _customerRepository;
        public GetCustomerByIdAsyncQueryHandler(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }
        public async Task<CustomerResponse> Handle(GetCustomerByIdAsyncQuery request, CancellationToken cancellationToken)
        {
            var customer = await _customerRepository.GetByIdAsync(request.Id, cancellationToken)
                ?? throw new NotFoundException(nameof(Customer), request.Id);

            return customer.ToResponse();
        }
    }
    public class GetCustomerByIdAsyncQueryValidator : AbstractValidator<GetCustomerByIdAsyncQuery>
    {
        public GetCustomerByIdAsyncQueryValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Id must be greater than 0.");
        }
    }
}
