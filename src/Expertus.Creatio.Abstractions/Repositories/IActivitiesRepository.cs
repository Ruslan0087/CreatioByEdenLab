using System;
using System.Threading.Tasks;

namespace Expertus.Creatio.Abstractions.Repositories;

public interface IActivitiesRepository
{
    Task ArchiveAsync(DateTime limitDate);
}
