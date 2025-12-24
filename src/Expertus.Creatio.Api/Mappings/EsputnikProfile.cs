using AutoMapper;
using Expertus.Creatio.Contracts.EmailCampaigns;
using Expertus.Creatio.Contracts.Messages.Esputnik;
using Expertus.Creatio.Contracts.Public.Esputnik;
using Expertus.Creatio.Core.Features.EmailCampaigns.Commands;
using Expertus.Creatio.Core.Features.EmailCampaigns.Dto;
using Expertus.Creatio.Data.Integrations.Esputnik.ContactActivities;
using System.Collections.Generic;

namespace Expertus.Creatio.Api.Mappings;

public class EsputnikProfile : Profile
{
    public EsputnikProfile()
    {
        CreateMap<IEnumerable<SaveEsputnikContactEmailActivityRequest>, SaveEsputnikContactEmailActivity>()
            .ForCtorParam(nameof(SaveEsputnikContactEmailActivity.Activities), opt => opt.MapFrom(y => y));
        CreateMap<SaveEsputnikContactEmailActivityRequest, EsputnikContactEmailActivity>()
            .ForMember(x => x.StringAudienceId, opt => opt.MapFrom(y => y.ExternalRequestId))
            .ForMember(x => x.StringContactId, opt => opt.MapFrom(y => y.ExternalCustomerId))
            .ForMember(x => x.Status, opt => opt.MapFrom(y => y.ActivityStatus))
            .ForMember(x => x.UpdateDateTime, opt => opt.MapFrom(y => y.ActivityDateTime));
        CreateMap<EsputnikContactEmailActivity, EmailCampaignAudienceItem>()
            .ForMember(x => x.Id, opt => opt.MapFrom(y => y.AudienceId));
        CreateMap<IEnumerable<EsputnikContactEmailActivity>, UpdateEmailCampaignAudienceCommand>()
            .ForCtorParam(nameof(UpdateEmailCampaignAudienceCommand.Items), opt => opt.MapFrom(y => y));
        CreateMap<EsputnikContactEmailActivity, UnsubscribeContactDirectionItem>()
            .ForMember(x => x.EmailCampaignAudienceId, opt => opt.MapFrom(y => y.AudienceId));
        CreateMap<IEnumerable<EsputnikContactEmailActivity>, UnsubscribeContactDirectionCommand>()
            .ForCtorParam(nameof(UnsubscribeContactDirectionCommand.Items), opt => opt.MapFrom(y => y));

        CreateMap<EsputnikGetContactActivity, EmailCampaignAudienceItem>()
            .ForMember(x => x.Id, opt => opt.MapFrom(y => y.AudienceId));
        CreateMap<EsputnikGetContactActivity, UnsubscribeContactDirectionItem>()
            .ForMember(x => x.EmailCampaignAudienceId, opt => opt.MapFrom(y => y.AudienceId));
        CreateMap<IEnumerable<EsputnikGetContactActivity>, UpdateEmailCampaignAudienceCommand>()
            .ForCtorParam(nameof(UpdateEmailCampaignAudienceCommand.Items), opt => opt.MapFrom(y => y));
        CreateMap<IEnumerable<EsputnikGetContactActivity>, UnsubscribeContactDirectionCommand>()
            .ForCtorParam(nameof(UnsubscribeContactDirectionCommand.Items), opt => opt.MapFrom(y => y));
    }
}
