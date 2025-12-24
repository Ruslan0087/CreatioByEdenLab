using AutoMapper;
using Expertus.Creatio.Contracts.Configuration.Orders;
using Expertus.Creatio.Core.Features.OrderProducts.Queries;

namespace Expertus.Creatio.Api.Mappings;

public class ConfigurationMapping : Profile
{
    public ConfigurationMapping()
    {
        CreateMap<CalculateOrderProductEndDateRequest, CalculateOrderProductEndDateQuery>();
    }
}
