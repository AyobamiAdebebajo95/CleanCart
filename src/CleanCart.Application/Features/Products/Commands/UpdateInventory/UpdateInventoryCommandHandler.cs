using CleanCart.Domain.Interfaces;
using MediatR;

namespace CleanCart.Application.Features.Products.Commands.UpdateInventory;

public class UpdateInventoryCommandHandler : IRequestHandler<UpdateInventoryCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateInventoryCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task Handle(UpdateInventoryCommand request, CancellationToken cancellationToken)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(request.ProductId, cancellationToken)
            ?? throw new KeyNotFoundException($"Product '{request.ProductId}' not found.");

        product.Update(product.Name, product.Description, product.Price, request.NewStockQuantity, product.Category);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
