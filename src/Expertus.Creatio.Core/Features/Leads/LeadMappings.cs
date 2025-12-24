using AutoMapper;
using Expertus.Creatio.Core.Events.Leads;
using Expertus.Creatio.Data.Entities;

namespace Expertus.Creatio.Core.Features.Leads;

public class LeadMappings : Profile
{
    public LeadMappings()
    {
        CreateMap<EdlLeadImport, Id3LeadReceived>();
    }
}
