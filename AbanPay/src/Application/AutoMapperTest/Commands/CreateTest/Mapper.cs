namespace AbanPay.Application.AutoMapperTest.Commands.CreateTest;

public class Mapper : Profile
{

    public Mapper()
    {

        CreateMap<TestAutoMapperCommand, CompleteVersion>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Family, opt => opt.MapFrom(src => src.Family))
            .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.Name + src.Family));

    }

}
