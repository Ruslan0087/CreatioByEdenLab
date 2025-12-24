using System;
using System.Threading.Tasks;

namespace Expertus.Creatio.Abstractions.Repositories;

public interface ILeadsRepository
{
    Task ArchiveAsync(DateTime limitDate);
    Task UpdateLeadNameAsync(Guid leadId);
}
