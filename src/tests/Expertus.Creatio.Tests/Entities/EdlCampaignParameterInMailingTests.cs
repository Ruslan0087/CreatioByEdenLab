using Edenlab.Creatio.Tests.Unit.Sdk.AutoFixture;
using Expertus.Creatio.Data.Entities;

namespace Expertus.Creatio.Tests.Entities;

public class EdlCampaignParameterInMailingTests
{
    private readonly CreatioFixture _fixture = new();

    [Fact]
    public void SetMailingId_ShouldSetMailingId_WhenMailingIdIsEmpty()
    {
        var entity = _fixture.Build<EdlCampaignParameterInMailing>()
            .With(x => x.MailingId, string.Empty)
            .Create();

        entity.SetMailingId();

        entity.MailingId.Should().NotBeEmpty();
        entity.MailingId.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public void SetMailingId_CheckCorrectMailingId()
    {
        var campaignParameterInMailingId = Guid.NewGuid();
        var sysModuleReportId = Guid.NewGuid();
        var entity = _fixture.Build<EdlCampaignParameterInMailing>()
            .With(x => x.Id, campaignParameterInMailingId)
            .With(x => x.SysModuleReportId, sysModuleReportId)
            .With(x => x.MailingId, string.Empty)
            .Create();

        entity.SetMailingId();

        var mailingId = campaignParameterInMailingId.ToString("N") + sysModuleReportId.ToString("N");
        mailingId.Should().Be(entity.MailingId);
    }

    [Fact]
    public void SetMailingId_ShouldNotSetMailingId_WhenMailingIdIsNotNull()
    {
        var mailingId = "Some mailingId test value";
        var entity = _fixture.Build<EdlCampaignParameterInMailing>()
            .With(x => x.MailingId, mailingId)
            .Create();

        entity.SetMailingId();

        mailingId.Should().Be(entity.MailingId);
    }
}
