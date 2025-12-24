using AutoMapper;
using Expertus.Creatio.Contracts.Public.Id3.Leads;
using Expertus.Creatio.Contracts.Public.Id3.Lots;
using Expertus.Creatio.Contracts.Public.Id3.Orders;
using Expertus.Creatio.Contracts.Public.Id3.Users;
using Expertus.Creatio.Core.Events.Leads;
using Expertus.Creatio.Core.Features.Id3.Lots.Models;
using Expertus.Creatio.Core.Features.Id3.Orders.Commands;
using Expertus.Creatio.Core.Features.Id3.Users.Commands;
using Expertus.Creatio.Core.Features.Id3.Users.CreateUser;
using Expertus.Creatio.Core.Features.Id3.Users.Models;
using Expertus.Creatio.Core.Features.Id3.Users.UpdateCareer;
using Expertus.Creatio.Data.Contracts;
using Expertus.Creatio.Data.Integrations.Id3;
using Expertus.Creatio.Data.Lots;
using Expertus.Creatio.Data.Orders;
using System;
using System.Globalization;

namespace Expertus.Creatio.Api.Mappings;

public class Id3Mappings : Profile
{
    public Id3Mappings()
    {
        CreateMap<UpdateId3UserRequest, UpdateId3UserCommand>();
        CreateMap<UpdateId3EmailRequest, UpdateId3EmailCommand>();
        CreateMap<Id3CreateLeadRequest, Id3LeadReceived>();
        CreateMap<UpdateId3UserDirectionRequest, UserDirection>()
            .ForMember(x => x.DirectionId, opt => opt.MapFrom(y => y.DirectionId));
        CreateMap<GetActiveLotsResult, Id3GetActiveLotsResponse>();
        CreateMap<GetActiveLotsDataResult, Id3GetActiveLotsDataResponse>();
        CreateMap<GetActiveLotProductResult, Id3GetActiveLotProductResponse>();
        CreateMap<GetActiveLotsPagingMetaDataResult, Id3GetActiveLotPagingMetaDataResponse>();
        CreateMap<UpdateId3UserCareersRequest, UpdateId3UserCareersCommand>();
        CreateMap<CreateId3OrderRequest, CreateId3OrderCommand>();
        CreateMap<CreateId3OrderDeliveryRequest, CreateOrderDeliveryDto>();
        CreateMap<CreateId3OrderLotRequest, CreateOrderLotDto>()
            .ForMember(x => x.StartDate, opt => opt.MapFrom(y => DateTime.Parse(y.StartDate, new DateTimeFormatInfo(), DateTimeStyles.RoundtripKind)));
        CreateMap<CreateId3OrderLotParticipantRequest, CreateOrderLotParticipantDto>();
        CreateMap<Id3User, Id3UserResponse>()
            .ForMember(x => x.ContactId, opt => opt.MapFrom(y => y.Id));

        CreateMap<CreateId3UserRequest, CreateId3UserCommand>()
            .ForMember(x => x.Surname, opt => opt.MapFrom(y => y.LastName))
            .ForMember(x => x.GivenName, opt => opt.MapFrom(y => y.FirstName))
            .ForMember(x => x.BirthDate, opt => opt.MapFrom(y => DateTime.Parse(y.BirthDate, new DateTimeFormatInfo(), DateTimeStyles.RoundtripKind)));
    }
}
