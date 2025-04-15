using AbanPay.Application.Common.DTOs.Payment;

namespace AbanPay.Application.Payment.Queries.GetPayments;

public class GetPaymentsQueryHandler(IApplicationDbContext context,IMapper mapper)
    : IRequestHandler<GetPaymentsQuery, PaginatedList<GetPaymentsQueryDto>>
{
    private readonly IApplicationDbContext _context = context ?? throw new ArgumentNullException(nameof(context));
    private readonly IMapper _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));

    public async Task<PaginatedList<GetPaymentsQueryDto>> Handle(GetPaymentsQuery request,
        CancellationToken cancellationToken)
    {
        int paymentsTotalNumber = await _context.PanelPayments.CountAsync(cancellationToken);

        List<PanelPayment> payments = await context.PanelPayments
            .OrderByDescending(p => p.CreatedAt)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Include(x => x.Account!.PanelProfile)
            .Include(x => x.Account!.PanelTelegramuser)
            .ToListAsync(cancellationToken);
        
        List<GetPaymentsQueryDto> paymentDto = _mapper.Map<List<GetPaymentsQueryDto>>(payments);

        return new PaginatedList<GetPaymentsQueryDto>(paymentDto,paymentsTotalNumber,request.PageNumber,request.PageSize);
    }
}
