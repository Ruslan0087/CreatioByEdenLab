using System;
using System.Collections.Generic;
using System.Linq;
using Terrasoft.Core.Entities;
using Terrasoft.Core.Entities.Events;

[EntityEventListener(SchemaName = "BtcSupscriptionPeriods")]
public class BtcSupscriptionPeriodsEvents : BaseEntityEventListener
{
    public override void OnSaved(object sender, EntityAfterEventArgs e)
    {
        base.OnSaved(sender, e);
        var entity = (Entity)sender;
        if (e.ModifiedColumnValues.Any(x => x.Name == "BtcSubscriptionPeriodId"))
        {
            RecalculateAndSetPrescriptPeriods(entity);
        }
    }

    public override void OnDeleted(object sender, EntityAfterEventArgs e)
    {
        base.OnDeleted(sender, e);
        var entity = (Entity)sender;
        RecalculateAndSetPrescriptPeriods(entity);
    }

    private void RecalculateAndSetPrescriptPeriods(Entity entity)
    {
        var prescript = FindPrescript(entity);
        var periodsName = FindAllPeriodsName(prescript);
        SetPrescriptPeriodsName(prescript, periodsName);
        Terrasoft.Configuration.MsgChannelUtilities.PostMessageToAll("BtcSupscriptionPeriodsEvents", "UpdatePrescript");
    }

    private Entity FindPrescript(Entity entity)
    {
        var prescriptId = entity.GetTypedColumnValue<Guid>("BtcBtcPrescriptId");
        return Btech.Base.Entities.BtcEntityHelperBase.GetEntity("BtcPrescript", prescriptId, entity.UserConnection);
    }

    private List<string> FindAllPeriodsName(Entity prescript)
    {
        var subscriptionPeriods = Btech.Base.Entities.BtcEntityHelperBase.GetEntities("BtcSupscriptionPeriods",
            new Dictionary<string, object>
            {
                { "BtcBtcPrescript", prescript.PrimaryColumnValue }
            },
            new List<string> { "BtcSubscriptionPeriod.Name", "CreatedOn" }, prescript.UserConnection, false, false);
            
        var subscriptionsOrdered = subscriptionPeriods.OrderBy(x => x.GetTypedColumnValue<DateTime>("CreatedOn"));
        var periodsName = subscriptionsOrdered.Select(x => x.GetTypedColumnValue<string>("BtcSubscriptionPeriod_Name")).ToList();
        return periodsName;
    }

    private void SetPrescriptPeriodsName(Entity prescript, List<string> periodsName)
    {
        var name = "";

        for (var i = 0; i < periodsName.Count; i++)
        {
            var prefix = ", ";
            name += i == 0 ? periodsName[i] : prefix + periodsName[i];
        }
        prescript.SetColumnValue("BtcSubscriptionPeriodsText", name);
        prescript.Save(false);
    }
}
