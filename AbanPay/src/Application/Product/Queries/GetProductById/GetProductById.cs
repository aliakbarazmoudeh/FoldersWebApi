using AbanPay.Application.Common.Interfaces;
using AbanPay.Application.Common.Models;
using AbanPay.Domain.Entities;

namespace AbanPay.Application.Product.Queries.GetProductById;

public record GetProductByIdQuery : IRequest<PanelProduct?>
{
    public int? ProductId { get; init; }
}

public class GetProductByIdQueryHandler(IApplicationDbContext context) : IRequestHandler<GetProductByIdQuery, PanelProduct?>
{
    private readonly IApplicationDbContext _context = context;

    public async Task<PanelProduct?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
      return await _context.PanelProducts.FindAsync(request.ProductId, cancellationToken);
    }
}

