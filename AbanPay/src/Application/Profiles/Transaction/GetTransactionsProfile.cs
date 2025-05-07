using AbanPay.Application.DTOs.Transaction;
using AbanPay.Domain.Enums;

namespace AbanPay.Application.Profiles.Transaction;

public class GetTransactionsProfile : Profile
{
    public GetTransactionsProfile()
    {
        CreateMap<PanelTransaction, GetTransactionsQueryDto>()
            .ForMember(dest => dest.FullName, opt => 
                opt.MapFrom(src => src.Account.Name))
            .ForMember(dest => dest.Flow, opt =>
                opt.MapFrom(src => src.Flow.ToString()))
            .ForMember(dest => dest.Status, opt =>
                opt.MapFrom(src => src.Status.ToString()));
    }
}
