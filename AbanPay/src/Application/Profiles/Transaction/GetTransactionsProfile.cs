using AbanPay.Application.DTOs.Transaction;
using AbanPay.Domain.Enums;

namespace AbanPay.Application.Profiles.Transaction;

public class GetTransactionsProfile : Profile
{
    public GetTransactionsProfile()
    {
        // CreateMap<PanelStock, StockBaseDto>();
        // CreateMap<PanelAccount, AccountIncludeProfileDto>();
        // TODO: you have to change type to Flow
        CreateMap<PanelTransaction, GetTransactionsQueryDto>()
            .ForMember(dest => dest.FullName,
            opt => opt.MapFrom(src =>
                src.Account.Name))
            .ForMember(dest=>dest.Type, 
                opt => opt.MapFrom(src=>src.Flow ? Flows.Inbound: Flows.Outbound));
    }
}
