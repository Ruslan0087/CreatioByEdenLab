using Edenlab.Creatio.Abstractions.Macros;
using Expertus.Creatio.Abstractions.Persistence;
using Microsoft.Extensions.Logging;
using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.GuaranteeCard;

[Macros("GuaranteeCardOrganizationInfo")]
public class GuaranteeCardOrganizationInfoMacro : IMacros
{
    private readonly IDbContext _dbContext;
    private readonly ILogger<GuaranteeCardOrganizationInfoMacro> _logger;

    public GuaranteeCardOrganizationInfoMacro(
        IDbContext dbContext,
        ILogger<GuaranteeCardOrganizationInfoMacro> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<string> GetValueAsync(object value, string[] arguments)
    {
        try
        {
            var organizationId = new Guid((string)value);

            var organization = await _dbContext.Accounts.FindAsync(organizationId);

            if (organization == null)
            {
                return string.Empty;
            }

            return organization.IsIndividualEntrepreneur()
                ? string.Format(
                    "{0}\nІПН {1}", organization.BtcFullName, organization.BtcEDRPOU1)
                : string.Format(
                    "Директору\n{0}\n{1}",
                    organization.Name,
                    CultureInfo.InvariantCulture.TextInfo.ToTitleCase(organization.BtcNameContactPerson?.ToLower()));
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "An error occurred while executing the GuaranteeCardStartDate macro");
            return string.Empty;
        }
    }
}
