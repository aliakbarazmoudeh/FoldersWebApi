using AbanPay.Application.Bank.Commands.UpdateBank;

namespace AbanPay.Application.Profiles.Bank;

public class UpdateBankCommandProfile : Profile
{
    public UpdateBankCommandProfile()
    {
        CreateMap<UpdateBankCommand, PanelBank>()
            .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
    }
}
