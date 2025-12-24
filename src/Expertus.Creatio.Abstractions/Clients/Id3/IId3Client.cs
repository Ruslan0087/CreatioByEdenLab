using Expertus.Creatio.Data.Integrations.Id3;
using Expertus.Creatio.Data.Integrations.Id3.Accounts;
using Expertus.Creatio.Data.Integrations.Id3.Autologin;
using Expertus.Creatio.Data.Integrations.Id3.Jobs;
using Expertus.Creatio.Data.Integrations.Id3.Licenses;
using Expertus.Creatio.Data.Integrations.Id3.Profiles;
using Expertus.Creatio.Data.Integrations.Id3.Users;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Abstractions.Clients.Id3;

public interface IId3Client
{
    Task<Id3ChangeUserEmailResponse> ChangeUserEmailAsync(Id3ChangeUserEmailRequest request, CancellationToken cancellationToken);
    Task<Id3PutProfileResponse> PutProfileAsync(Id3PutProfileRequest request, CancellationToken cancellationToken);
    Task<Id3UpdateProfileResponse> UpdateProfileAsync(Id3UpdateProfileRequest request, CancellationToken cancellationToken);
    Task<Id3UpdateUserDirectionResponse?> UpdateProfileDirectionsAsync(string userId, ICollection<Id3UpdateUserDirectionRequest> request, CancellationToken cancellationToken);
    Task<Id3AutoLoginSendIdResponse> GetSendIdAsync(CancellationToken cancellationToken);
    Task UpdateAccountAsync(string edpou, Id3UpdateAccountRequest request, CancellationToken cancellationToken);
    Task UpdateJobAsync(Id3UpdateJobRequest request, CancellationToken cancellationToken);
    Task UpdateUserCareerAsync(string userId, Id3UpdateUserCareerRequest request, CancellationToken cancellationToken);

    Task ChangeUserLicenseAsync(Id3ChangeUserLicenseRequest request, CancellationToken cancellationToken);
    Task<Id3Response> UpdateLicenseAsync(Id3UpdateLicenseRequest request, CancellationToken cancellationToken);
    Task<Id3LicenseLinkResponse> GetLicenseLinkAsync(Id3LicenseLinkRequest request, CancellationToken cancellationToken = default);
}
