using AutoMapper;
using Expertus.Creatio.Core.Features.Id3.Users.CreateUser;
using Expertus.Creatio.Core.Features.Id3.Users.Models;
using Expertus.Creatio.Data.Entities;
using Expertus.Creatio.Data.Integrations.Id3.Users;

namespace Expertus.Creatio.Core.Features.Id3;

public class Id3MappingProfile : Profile
{
    public Id3MappingProfile()
    {
        CreateMap<Contact, Id3User>()
            .ForMember(x => x.UserId, opt => opt.MapFrom(y => y.BtcBitrixId))
            .ForMember(x => x.UpdateDate, opt => opt.MapFrom(y => y.ModifiedOn!.Value.ToString("o")))
            .ForMember(x => x.LastName, opt => opt.MapFrom(y => y.Surname))
            .ForMember(x => x.FirstName, opt => opt.MapFrom(y => y.GivenName));

        CreateMap<CreateId3UserCommand, Id3User>()
            .ForMember(x => x.LastName, opt => opt.MapFrom(y => y.Surname))
            .ForMember(x => x.FirstName, opt => opt.MapFrom(y => y.GivenName));
    }
}
