namespace Expertus.Creatio.Data.Entities;

public partial record OrderPrintFormSettingValue
{
    public static OrderPrintFormSettingValue CreateDefaultValue(Guid orderId, Guid printFormId, PrintFormSettingRule rule)
    {
        return new OrderPrintFormSettingValue
        {
            PrintFormSettingId = rule.PrintFormSettingId,
            SysModuleReportId = printFormId,
            OrderId = orderId,
            BooleanValue = rule.BooleanDefaultValue,
            GuidValue = rule.LookupDefaultValue
        };
    }
}
