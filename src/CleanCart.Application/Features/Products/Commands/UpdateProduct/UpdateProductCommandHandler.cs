using CleanCart.Domain.Interfaces;
using MediatR;

namespace CleanCart.Application.Features.Products.Commands.UpdateProduct;

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateProductCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Product '{request.Id}' not found.");

        product.Update(request.Name, request.Description, request.Price, request.StockQuantity, request.Category);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
