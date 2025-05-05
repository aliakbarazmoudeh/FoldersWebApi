using AbanPay.Application.Bank.Commands.CreateBank;

namespace AbanPay.Application.Profiles.Bank;

public class CreateBankCommandProfile : Profile
{
    public CreateBankCommandProfile()
    {
        CreateMap<CreateBankCommand, PanelBank>();
    }

}
