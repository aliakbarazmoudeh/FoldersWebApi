using AbanPay.Application.DTOs.Base;

namespace AbanPay.Application.Profiles.Transaction;

public class UpdateTransactionProfile : Profile
{
    public UpdateTransactionProfile()
    {
        
        CreateMap<PanelTransaction, TransactionBaseDto>()
            .ForAllMembers(opt=>opt.Condition((src, dest, srcMember) => srcMember != null));
    }
}
