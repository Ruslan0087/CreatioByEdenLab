namespace Expertus.Creatio.Data.Entities;

public partial record EdlCampaignParameterInMailing
{
    public void SetMailingId()
    {
        if (string.IsNullOrEmpty(MailingId))
        {
            MailingId = Id.ToString("N") + SysModuleReportId.ToString().Replace("-", string.Empty);
        }
    }
}
