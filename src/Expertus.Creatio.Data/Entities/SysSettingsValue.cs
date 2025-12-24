namespace Expertus.Creatio.Data.Entities;

public partial record SysSettingsValue
{
    public void ClearGuidValue()
    {
        GuidValue = null;
    }
}
