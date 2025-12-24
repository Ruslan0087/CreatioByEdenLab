using Expertus.Creatio.Contracts.EmailCampaigns;
using System.Collections.Generic;

namespace Expertus.Creatio.Contracts.Messages.Esputnik;

public record SaveEsputnikContactEmailActivity(IEnumerable<EsputnikContactEmailActivity> Activities);
