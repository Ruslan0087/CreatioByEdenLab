using System;
using System.Threading.Tasks;

namespace Expertus.Creatio.Abstractions.Repositories;

public interface IEmailCampaignAudienceRepository
{
    public Task UpdateStatusAsync(Guid id, string? status, DateTime? updateDate);
}
