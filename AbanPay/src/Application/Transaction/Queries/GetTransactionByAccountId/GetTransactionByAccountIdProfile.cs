namespace AbanPay.Application.Transaction.Queries.GetTransactionByAccountId;

public class GetTransactionByAccountIdProfile : Profile
{
    public GetTransactionByAccountIdProfile()
    {
        CreateMap<PanelTransaction,GetTransactionByAccountIdDto>()
            .ForMember(dest=>dest.FullName, opt=>opt.MapFrom(src=>src.Account.Name));
    }
}
