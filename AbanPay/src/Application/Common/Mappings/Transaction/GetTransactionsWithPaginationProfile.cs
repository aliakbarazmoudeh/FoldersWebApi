using AbanPay.Application.Order.Queries.GetOrdersByAccountIdWithPagination;

namespace AbanPay.Application.Common.Mappings.Transaction;

public class GetTransactionsWithPaginationProfile : Profile
{
    public GetTransactionsWithPaginationProfile()
    {
        CreateMap<PanelProduct, ProductDto>();
        CreateMap<PanelTransaction, GetTransactionsWithPaginationDto>();
    }
}
