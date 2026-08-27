using ECommerce.Application.DTOs.Customers;
using ECommerce.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using ECommerce.Application.Features.CustomerFeatures.Command.RegisterCustomer;
using ECommerce.Application.Features.CustomerFeatures.Command.UpgradeVip;
using ECommerce.Application.Features.CustomerFeatures.Query.GetCustomerById;
namespace ECommerce.API.Controllers;

public sealed class CustomersController : BaseApiController
{
    private readonly IMediator _mediator;
    public CustomersController( IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CustomerResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var customer = await _mediator.Send(new GetCustomerByIdAsyncQuery(id), cancellationToken);
        return Ok(customer);
    }

    [HttpPost]
    public async Task<ActionResult<CustomerResponse>> Create([FromBody] CreateCustomerRequest request, CancellationToken cancellationToken)
    {
        var created = await _mediator.Send(new RegisterCustomerCommand(request.Email, request.FullName, request.IsVip), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPost("{id:int}/upgrade-vip")]
    public async Task<IActionResult> UpgradeVip(int id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new UpgradeVipCommand(id)  , cancellationToken);
        return Ok(new { message = "Customer upgraded to VIP successfully." });
    }
}
