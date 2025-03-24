using AbanPay.Application.Common.DTOs;

namespace AbanPay.Application.Payment.Queries.GetPaymentsWithPagination;

public class GetPaymentsWithPaginationQueryHandler(IApplicationDbContext context,IMapper mapper)
    : IRequestHandler<GetPaymentsWithPaginationQuery, PaginatedList<PaymentDto>>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));
    private readonly IMapper _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));

    public async Task<PaginatedList<PaymentDto>> Handle(GetPaymentsWithPaginationQuery request,
        CancellationToken cancellationToken)
    {
        int paymentsTotalNumber = await _context.PanelPayments.CountAsync(cancellationToken);

        List<PanelPayment> payments = await context.PanelPayments
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Include(x => x.Account!.PanelProfile)
            .Include(x => x.Account!.PanelTelegramuser)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);
        
        List<PaymentDto> paymentDto = _mapper.Map<List<PaymentDto>>(payments);

        return new PaginatedList<PaymentDto>(paymentDto,paymentsTotalNumber,request.PageNumber,request.PageSize);
    }
}
