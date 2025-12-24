using Btech.Base.Entities;
using Common.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using Terrasoft.Configuration;
using Terrasoft.Configuration.ESN;
using Terrasoft.Core;
using Terrasoft.Core.Entities;
using Terrasoft.Core.Entities.Events;
using Terrasoft.Core.Factories;

[EntityEventListener(SchemaName = "Contact")]
public class BtcContactEvents : BaseEntityEventListener
{
    private bool needSendContactPerson = false;
    private bool needCreateManagerInCampain = false;
    private bool needCreateManagerAndDelete = false;
    private Guid oldUsersGroupId;

    public override void OnSaving(object sender, EntityBeforeEventArgs e)
    {
        var logger = LogManager.GetLogger("BtcContactEvents OnSaving");
        logger.Warn($"Start OnSaving method");
        var entity = (Entity)sender;
        var userConnection = entity.UserConnection;

        logger.Warn($"Start check Validation");
        CheckValidColumnValue(entity);
        logger.Warn($"Finish check Validation");
        var changedColumnValues = entity.GetChangedColumnValues().ToList();
        logger.Warn($"Change column value BtcContactUsersGroup3Id");
        if (changedColumnValues.Exists(x => x.Name == "BtcContactUsersGroup3Id"))
        {
            var contactUsersGroupId = entity.GetTypedColumnValue<Guid>("BtcContactUsersGroup3Id");
            var oldContactUsersGroupId = entity.GetTypedOldColumnValue<Guid>("BtcContactUsersGroup3Id");
            if (oldContactUsersGroupId != Guid.Empty)
            {
                logger.Warn($"oldContactUsersGroupId is not Guid empty");
                if (changedColumnValues.Exists(x => x.Name == "Id"))
                {
                    logger.Warn($"Set needCreateManagerAndDelete and oldUsersGroupId");
                    needCreateManagerAndDelete = true;
                    oldUsersGroupId = oldContactUsersGroupId;
                    logger.Warn($"Finish set needCreateManagerAndDelete and oldUsersGroupId");
                }
                else
                {
                    logger.Warn($"find campainEntities");
                    var campainEntities = BtcEntityHelperBase.GetEntities("BtcMcferCampaign",
                        new Dictionary<string, object>
                        {
                            {
                                "[BtcManagerGroupsInCampaniaDetail:BtcBtcMcferCampaign].BtcManagerGroup",
                                oldContactUsersGroupId
                            },
                            {
                                "[BtcManagersInCampania:BtcBtcMcferCampaign].BtcManagerInCampania",
                                entity.PrimaryColumnValue
                            }
                        }, userConnection);
                    logger.Warn($"Delete from Id campainEntities");
                    foreach (var campain in campainEntities)
                    {
                        var managersInCampaniaEntities = BtcEntityHelperBase.GetEntities("BtcManagersInCampania",
                            new Dictionary<string, object>
                            {
                                { "BtcManagerInCampania", entity.PrimaryColumnValue },
                                { "BtcBtcMcferCampaign", campain.PrimaryColumnValue }
                            }, userConnection);
                        for (var i = 0; i < managersInCampaniaEntities.Count; i++)
                        {
                            managersInCampaniaEntities[i].Delete();
                        }
                    }
                }
                logger.Warn($"Finish delete from campainEntities");
            }
            if (contactUsersGroupId != Guid.Empty)
            {
                logger.Warn($"Start contactUsersGroupId is not Guid empty");
                if (changedColumnValues.Exists(x => x.Name == "Id"))
                {
                    logger.Warn($"Set needCreateManagerInCampain");
                    needCreateManagerInCampain = true;
                    logger.Warn($"Finish set needCreateManagerInCampain");
                }
                else
                {
                    logger.Warn($"Start allCampainWithGroupEntities");
                    var allCampainWithGroupEntities = BtcEntityHelperBase.GetEntities("BtcMcferCampaign",
                        new Dictionary<string, object>
                        {
                            {
                                "[BtcManagerGroupsInCampaniaDetail:BtcBtcMcferCampaign].BtcManagerGroup",
                                contactUsersGroupId
                            }
                        }, new List<string> { "Id", "BtcCampaniaDayLimit", "BtcPriority" }, userConnection, false,
                        false);
                    logger.Warn($"Start set column for newManagerInCampainEntity");
                    foreach (var campaign in allCampainWithGroupEntities)
                    {
                        var newManagerInCampainEntity =
                            BtcEntityHelperBase.CreateEntity("BtcManagersInCampania", userConnection);
                        newManagerInCampainEntity.SetColumnValue("BtcBtcMcferCampaignId",
                            campaign.PrimaryColumnValue);
                        newManagerInCampainEntity.SetColumnValue("BtcManagerInCampaniaId",
                            entity.PrimaryColumnValue);
                        newManagerInCampainEntity.SetColumnValue("BtcLimitInManager",
                            campaign.GetTypedColumnValue<int>("BtcCampaniaDayLimit"));
                        newManagerInCampainEntity.SetColumnValue("BtcPrioritetInManagerId",
                            campaign.GetColumnValue("BtcPriorityId"));
                        newManagerInCampainEntity.Save(false);
                    }
                    logger.Warn($"Finish set column for newManagerInCampainEntity");
                }
            }
        }

        var contactPersonGuid1C = entity.GetTypedOldColumnValue<string>("BtcContactPersonGuid1C");
        if (!string.IsNullOrWhiteSpace(contactPersonGuid1C) && entity.GetChangedColumnValues().Any(x =>
            x.Name == "GivenName" ||
            x.Name == "Surname" ||
            x.Name == "MiddleName" ||
            x.Name == "BtcPINCode" ||
            x.Name == "Name"))
        {
            needSendContactPerson = true;
        }
        logger.Warn($"Finish OnSaving Method");
    }

    public override void OnSaved(object sender, EntityAfterEventArgs e)
    {
        var logger = LogManager.GetLogger("BtcContactEvents OnSaved");
        logger.Warn($"Start OnSaved method");
        var entity = (Entity)sender;
        var userConnection = entity.UserConnection;

        if (needSendContactPerson)
        {
            logger.Warn($"needSendContactPerson is true");
            needSendContactPerson = false;
            var service = BtcSendOrderTo1CHelper.GetInstance(userConnection);
            var pinPerson = entity.GetTypedColumnValue<string>("BtcPINCode");
            logger.Warn($"Send to 1C");
            var sendContractRes =
                service.SendTo1CByMapping(entity.PrimaryColumnValue, "BtcContactPersonMappingId", pinPerson);
            if (!sendContractRes.Item1)
            {
                throw new Exception("Помилка передачі в 1С. Текст помилки:" + sendContractRes.Item2);
            }
            sendContractRes = service.GetFrom1CByMapping(pinPerson, "BtcContactPersonMappingId", true);
            if (!sendContractRes.Item1)
            {
                throw new Exception("Помилка прийому з 1С. Текст помилки:" + sendContractRes.Item2);
            }
        }
        logger.Warn($"Finish OnSaved method");
    }

    public override void OnInserted(object sender, EntityAfterEventArgs e)
    {
        var logger = LogManager.GetLogger("BtcContactEvents OnInserted");
        logger.Warn($"Start OnInserted Method");
        var entity = (Entity)sender;
        var userConnection = entity.UserConnection;
        if (needCreateManagerAndDelete)
        {
            logger.Warn($"needCreateManagerAndDelete is true");
            needCreateManagerAndDelete = false;
            logger.Warn($"find campainEntities");
            var campainEntities = BtcEntityHelperBase.GetEntities("BtcMcferCampaign",
                new Dictionary<string, object>
                {
                    { "[BtcManagerGroupsInCampaniaDetail:BtcBtcMcferCampaign].BtcManagerGroup", oldUsersGroupId },
                    {
                        "[BtcManagersInCampania:BtcBtcMcferCampaign].BtcManagerInCampania",
                        entity.PrimaryColumnValue
                    }
                }, userConnection);
            logger.Warn($"Delete from Id campainEntities");
            foreach (var campain in campainEntities)
            {
                if (campain == null)
                    continue;
                var managersInCampaniaEntities = BtcEntityHelperBase.GetEntities("BtcManagersInCampania",
                    new Dictionary<string, object>
                    {
                        { "BtcManagerInCampania", entity.PrimaryColumnValue },
                        { "BtcBtcMcferCampaign", campain.PrimaryColumnValue }
                    }, userConnection);
                if (managersInCampaniaEntities != null && managersInCampaniaEntities.Count > 0)
                {
                    for (var i = 0; i < managersInCampaniaEntities.Count; i++)
                    {
                        managersInCampaniaEntities[i].Delete();
                    }
                }
            }
            logger.Warn($"Finish Delete from Id campainEntities");
            logger.Warn($"Set oldUsersGroupId Guid empty");
            oldUsersGroupId = Guid.Empty;
            logger.Warn($"Finish set oldUsersGroupId Guid empty");
        }
        if (needCreateManagerInCampain)
        {
            logger.Warn($"NeedCreateManagerInCampain is true");
            needCreateManagerInCampain = false;
            var contactUsersGroupId = entity.GetTypedColumnValue<Guid>("BtcContactUsersGroup3Id");
            var allCampainWithGroupEntities = BtcEntityHelperBase.GetEntities("BtcMcferCampaign",
                new Dictionary<string, object>
                {
                    {
                        "[BtcManagerGroupsInCampaniaDetail:BtcBtcMcferCampaign].BtcManagerGroup", contactUsersGroupId
                    }
                }, userConnection);
            logger.Warn($"Set allCampainWithGroupEntities");
            foreach (var campaign in allCampainWithGroupEntities)
            {
                var newManagerInCampaignEntity =
                    BtcEntityHelperBase.CreateEntity("BtcManagersInCampania", userConnection);
                newManagerInCampaignEntity.SetColumnValue("BtcBtcMcferCampaignId", campaign.PrimaryColumnValue);
                newManagerInCampaignEntity.SetColumnValue("BtcManagerInCampaniaId", entity.PrimaryColumnValue);
                newManagerInCampaignEntity.SetColumnValue("BtcLimitInManager",
                    campaign.GetTypedColumnValue<int>("BtcCampaniaDayLimit"));
                newManagerInCampaignEntity.SetColumnValue("BtcPrioritetInManagerId", campaign.GetColumnValue("BtcPriorityId"));
                newManagerInCampaignEntity.Save(false);
            }
        }
        logger.Warn($"Finish OnInserted Method");
    }

    public override void OnUpdated(object sender, EntityAfterEventArgs e)
    {
        var entity = (Entity)sender;
        var btcContactNote = entity.GetTypedColumnValue<string>("BtcContactNote");
        var btcContactNoteOld = e.ModifiedColumnValues.FirstOrDefault(x => x.Name == "BtcContactNote")?.Value.ToString();
        if (btcContactNoteOld != null && btcContactNoteOld != btcContactNote)
        {
            var contactId = entity.GetColumnValue("Id");
            var leadObjects = BtcEntityHelperBase.GetEntities("Lead",
                new Dictionary<string, object> { { "QualifiedContact.Id", contactId } }, new List<string>(),
                entity.UserConnection);
            if (leadObjects.Count > 0)
            {
                foreach (var lead in leadObjects)
                {
                    lead.SetColumnValue("BtcContactNote", btcContactNote);
                    lead.Save(false);
                    MsgChannelUtilities.PostMessage(entity.UserConnection, "BtcContactEventsNoteChange", btcContactNote);
                }
            }
        }

        if (e.ModifiedColumnValues.Any(x => x.Name == "Surname"))
        {
            var newName = entity.GetTypedColumnValue<string>("Surname");
            var oldName = (string)e.ModifiedColumnValues.FindByName("Surname").OldValue;
            var message = $"Прізвище змінено з: {oldName}, на: {newName}";
            SetToESNAboutChangeColumn(entity, message);
        }

        if (e.ModifiedColumnValues.Any(x => x.Name == "GivenName"))
        {
            var newName = entity.GetTypedColumnValue<string>("GivenName");
            var oldName = (string)e.ModifiedColumnValues.FindByName("GivenName").OldValue;
            var message = $"Ім'я змінено з: {oldName}, на: {newName}";
            SetToESNAboutChangeColumn(entity, message);
        }

        if (e.ModifiedColumnValues.Any(x => x.Name == "MiddleName"))
        {
            var newName = entity.GetTypedColumnValue<string>("MiddleName");
            var oldName = (string)e.ModifiedColumnValues.FindByName("MiddleName").OldValue;
            var message = $"По батькові змінено з: {oldName}, на: {newName}";
            SetToESNAboutChangeColumn(entity, message);
        }

        if (e.ModifiedColumnValues.Any(x => x.Name == "BtcIPN"))
        {
            var newIpn = entity.GetTypedColumnValue<string>("BtcIPN");
            var oldIpn = (string)e.ModifiedColumnValues.FindByName("BtcIPN").OldValue;
            var message = $"ІПН змінено з: {oldIpn}, на: {newIpn}";
            SetToESNAboutChangeColumn(entity, message);
        }

        if (e.ModifiedColumnValues.Any(x => x.Name == "JobTitle"))
        {
            var newJobTitle = entity.GetTypedColumnValue<string>("JobTitle");
            var oldJobTitle = (string)e.ModifiedColumnValues.FindByName("JobTitle").OldValue;
            var message = $"Повну назва посади змінено з: {oldJobTitle}, на: {newJobTitle}";
            SetToESNAboutChangeColumn(entity, message);
        }

        if (e.ModifiedColumnValues.Any(x => x.Name == "JobId"))
        {
            var newJob = entity.GetTypedColumnValue<Guid>("JobId");
            var oldJob = (Guid?)e.ModifiedColumnValues.FindByName("JobId").OldValue ?? Guid.Empty;
            var newJobEnt = BtcEntityHelperBase.GetEntity("Job", newJob, entity.UserConnection);
            var oldJobEnt = BtcEntityHelperBase.GetEntity("Job", oldJob, entity.UserConnection);
            var message = $"Посаду змінено з: {oldJobEnt?.GetTypedColumnValue<string>("Name")}, на: {newJobEnt?.GetTypedColumnValue<string>("Name")}";
            SetToESNAboutChangeColumn(entity, message);
        }
    }

    public override void OnDeleted(object sender, EntityAfterEventArgs e)
    {
        var entity = (Entity)sender;
        var checkPin = entity.GetTypedColumnValue<string>("BtcPINCode");
        var pinCode = BtcEntityHelperBase.GetEntities("BtcPINCode",
            new Dictionary<string, object> { { "BtcPinCode", checkPin } }, entity.UserConnection).FirstOrDefault();
        pinCode?.Delete();
    }

    private void SetToESNAboutChangeColumn(Entity currentEntity, string message)
    {
        var centerFactory = ClassFactory.Get<IEsnCenterFactory>();
        var esnCenter = centerFactory.CreateEsnCenter(currentEntity.UserConnection);
        var esnMessage = new EsnWriteMessageDTO
        {
            SchemaUId = currentEntity.Schema.UId,
            EntityId = currentEntity.PrimaryColumnValue,
            Message = message
        };
        esnCenter.PostMessage(esnMessage);
    }

    private void CheckValidColumnValue(Entity entity)
    {
        if (entity.GetChangedColumnValues().Any(x => x.Name == "Id"))
        {
            return;
        }
        if (entity.GetChangedColumnValues().Any(x => x.Name == "BtcIPN"))
        {
            var ipnChange = entity.GetTypedColumnValue<string>("BtcIPN");
            CheckValidIPN(ipnChange);
        }
    }

    private void CheckValidIPN(string ipn)
    {
        var allChar = ipn.ToCharArray();
        if (allChar.Length == 10)
        {
            for (var i = 0; i < allChar.Length; i++)
            {
                if (!char.IsNumber(allChar[i]))
                    throw new Exception("Некоректне значення поля ІПН! Перевірте правильність введених даних.");
            }
        }
        else
        {
            throw new Exception("Невірна кількість символів! Перевірте правильність введених даних в полі ІПН.");
        }
    }
}
