using System;
using System.Linq;
using Terrasoft.Core.Entities;
using Terrasoft.Core.Entities.Events;

[EntityEventListener(SchemaName = "Lead")]
public class BtcLeadEvents : BaseEntityEventListener
{
    public override void OnSaved(object sender, EntityAfterEventArgs e)
    {
        var entity = (Entity)sender;
        var processingPassed = entity.GetTypedColumnValue<bool>("BtcProcessingPassed");

        var needPostProcessing = e.ModifiedColumnValues.Any(x => x.Name == "BtcContragentPin" ||
                                                                 x.Name == "BtcProductVersionCode" ||
                                                                 x.Name == "BtcMainProductCode" ||
                                                                 x.Name == "BtcBitrixId" ||
                                                                 x.Name == "BtcCampaniaEventId" ||
                                                                 x.Name == "BtcLeadMainProductId" ||
                                                                 x.Name == "BtcCampaniyaTypeId" ||
                                                                 x.Name == "JobId" ||
                                                                 x.Name == "BtcJobId3");
        if (needPostProcessing && !processingPassed
                               && (entity.GetTypedColumnValue<Guid>("QualifyStatusId")== new Guid("d790a45d-03ff-4ddb-9dea-8087722c582c")/*Кваліфікація*/
                                   || entity.GetTypedColumnValue<Guid>("QualifyStatusId")== new Guid("ceb70b3c-985f-4867-ae7c-88f9dd710688")/*Новий*/))
        {
            BtcMTSFERLeadHelper.SetLookupColumnValuesInLead(entity, e.ModifiedColumnValues);
        }
    }
}
