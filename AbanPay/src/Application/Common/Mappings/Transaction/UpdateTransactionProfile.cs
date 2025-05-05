namespace AbanPay.Application.Common.Mappings.Transaction;

public class UpdateTransactionProfile : Profile
{
    public UpdateTransactionProfile()
    {
        
        CreateMap<PanelTransaction, TransactionBaseDto>()
            .ForAllMembers(opt=>opt.Condition((src, dest, srcMember) => srcMember != null));
    }
}
