using AbanPay.Application.DTOs.Transaction;

namespace AbanPay.Application.Common.Mappings.Transaction;

public class GetTransactionsProfile : Profile
{
    public GetTransactionsProfile()
    {
        CreateMap<PanelStock, StockBaseDto>();
        CreateMap<PanelAccount, AccountBaseDto>();
        CreateMap<PanelTransaction, GetTransactionsQueryDto>();
    }
}
