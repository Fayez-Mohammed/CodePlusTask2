using ECommerce.Application.Command.UpgradeVip;
using ECommerce.Application.DTOs.Products;
using ECommerce.Application.Features.ProductFeatures.Command.CreateProduct;
using ECommerce.Application.Features.ProductFeatures.Command.DeleteProduct;
using ECommerce.Application.Features.ProductFeatures.Query.GetAllProducts;
using ECommerce.Application.Features.ProductFeatures.Query.GetProductById;
using ECommerce.Application.Interfaces.Services;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

public sealed class ProductsController : BaseApiController
{
    private readonly IMediator _mediatr;

    public ProductsController(IMediator mediatr)
    {
        _mediatr = mediatr;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProductResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var products = await _mediatr.Send(new GetAllProductsAsyncQuery(), cancellationToken);
        return Ok(products);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var product = await _mediatr.Send(new GetProductByIdAsyncQuery(id), cancellationToken);
        return Ok(product);
    }

    [HttpPost]
    public async Task<ActionResult<ProductResponse>> Create([FromBody] CreateProductRequest request, CancellationToken cancellationToken)
    {
        var created = await _mediatr.Send(new CreateProductAsyncCommand(request.Name,request.SKU,request.Price,request.StockQuantity), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductRequest request, CancellationToken cancellationToken)
    {
        await _mediatr.Send(new UpdateProductAsyncCommand(id,request.Name,request.SKU,request.Price,request.StockQuantity), cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _mediatr.Send(new DeleteProductAsyncCommand(id), cancellationToken);
        return NoContent();
    }
}
