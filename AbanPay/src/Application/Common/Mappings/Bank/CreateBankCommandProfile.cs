using AbanPay.Application.Bank.Commands.CreateBank;

namespace AbanPay.Application.Common.Mappings.Bank;

public class CreateBankCommandProfile : Profile
{

    CreateBankCommandProfile()
    {
        CreateMap<CreateBankCommand, PanelBank>();
    }

}
