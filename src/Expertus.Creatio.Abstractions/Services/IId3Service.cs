using Expertus.Creatio.Data.Jobs;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Abstractions.Services;

public interface IId3Service
{
    Task ChangeContactEmailAsync(Guid contactId, CancellationToken cancellationToken = default);
    Task PutContactAsync(Guid contactId, CancellationToken cancellationToken = default);
    Task UpdateContactAsync(Guid contactId, CancellationToken cancellationToken = default);
    Task CreateLeadsAsync(Guid batchId, CancellationToken cancellationToken);
    Task CreateExcelLeadsAsync(CancellationToken cancellationToken);
    Task UpdateContactDirectionsAsync(Guid contactId, CancellationToken cancellationToken = default);
    Task BatchUpdateContactDirectionsAsync(int? daysToProcess, CancellationToken cancellationToken = default);
    Task UpdateSendIdAsync(CancellationToken cancellationToken);
    Task UpdateJobAsync(UpdateJobDto jobDto, CancellationToken cancellationToken);
    Task UpdateUserCareerAsync(Guid contactCareerId, CancellationToken cancellationToken);
    Task UpdateAccountAsync(string edpou, string fullName, CancellationToken cancellationToken = default);
    Task<IAsyncDisposable> AcquireUserLockAsync(Guid contactId, CancellationToken cancellationToken = default);
    Task<IAsyncDisposable> AcquireContactCareerLockAsync(Guid contactId, CancellationToken cancellationToken = default);

    Task ChangeContactLicenseAsync(Guid licenseId, Guid contactId, CancellationToken cancellationToken = default);
    Task UpdateLicenseAsync(Guid licenseId, CancellationToken cancellationToken = default);
    Task GetLicenseLinkAsync(Guid licenseId, CancellationToken cancellationToken = default);

    // Jobs
    Task<string> GenerateJobCode(CancellationToken cancellationToken = default);
}
