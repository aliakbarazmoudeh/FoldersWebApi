namespace AbanPay.Application.Transaction.Queries.GetTransactionById;

public class GetTransactionByIdProfile: Profile
{

    public GetTransactionByIdProfile()
    {
        CreateMap<PanelTransaction, GetTransactionByIdDto>()
            .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.Account.Name));
    }
}
