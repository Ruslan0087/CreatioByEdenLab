using Btech;
using Btech.Base.Entities;
using Common.Logging;
using System;
using System.Collections.Generic;
using Terrasoft.Core;

public class BtcSendOrderTo1CHelper
{
    public UserConnection UserConnection { get; }

    public BtcSendOrderTo1CHelper(UserConnection userConnection)
    {
        UserConnection = userConnection;
    }

    public static BtcSendOrderTo1CHelper GetInstance(UserConnection userConnection)
    {
        return new BtcSendOrderTo1CHelper(userConnection);
    }

    public void SendOrderTo1C(Guid orderId)
    {
        var orderEntity = BtcEntityHelperBase.GetEntity("Order", orderId, UserConnection);
        try
        {
            if (orderEntity != null)
            {
                var accountId = orderEntity.GetTypedColumnValue<Guid>("AccountId");
                string pin;
                var ownerId = orderEntity.GetTypedColumnValue<Guid>("OwnerId");
                if (ownerId != Guid.Empty)
                {
                    var ownerEnt = BtcEntityHelperBase.GetEntity("Contact", ownerId, UserConnection);
                    pin = ownerEnt.GetTypedColumnValue<string>("BtcPINCode");
                    var sendOwnerRes = SendTo1CByMapping(ownerId, "BtcOrderOwnerMappingId", pin);
                    if (!sendOwnerRes.Item1)
                    {
                        throw new Exception("Помилка передачі в 1С. Текст помилки:" + sendOwnerRes.Item2);
                    }
                    sendOwnerRes = GetFrom1CByMapping(pin, "BtcOrderOwnerMappingId", true);
                    if (!sendOwnerRes.Item1)
                    {
                        throw new Exception("Помилка прийому з 1С. Текст помилки:" + sendOwnerRes.Item2);
                    }
                }

                var accountEnt = BtcEntityHelperBase.GetEntity("Account", accountId, UserConnection);
                if (accountId != Guid.Empty && accountEnt != null)
                {
                    pin = accountEnt.GetTypedColumnValue<string>("BtcPIN");
                    var sendAccountRes = SendTo1CByMapping(accountId, "BtcAccountMappingId", pin);
                    if (!sendAccountRes.Item1)
                    {
                        throw new Exception("Помилка передачі в 1С. Текст помилки:" + sendAccountRes.Item2);
                    }
                    sendAccountRes = GetFrom1CByMapping(pin, "BtcAccountMappingId", true);
                    if (!sendAccountRes.Item1)
                    {
                        throw new Exception("Помилка прийому з 1С. Текст помилки:" + sendAccountRes.Item2);
                    }
                }
                var contactId = orderEntity.GetTypedColumnValue<Guid>("ContactId");
                var contactEnt = BtcEntityHelperBase.GetEntity("Contact", contactId, UserConnection);
                if (contactId != Guid.Empty && contactEnt != null)
                {
                    pin = contactEnt.GetTypedColumnValue<string>("BtcPINCode");
                    var sendContactRes = SendTo1CByMapping(contactId, "BtcContactMappingId", pin);
                    if (!sendContactRes.Item1)
                    {
                        throw new Exception("Помилка передачі в 1С. Текст помилки:" + sendContactRes.Item2);
                    }
                    sendContactRes = GetFrom1CByMapping(pin, "BtcContactMappingId", true);
                    if (!sendContactRes.Item1)
                    {
                        throw new Exception("Помилка прийому з 1С. Текст помилки:" + sendContactRes.Item2);
                    }
                }
                var organizationId = orderEntity.GetTypedColumnValue<Guid>("BtcOrganizationId");
                if (organizationId != Guid.Empty)
                {
                    var sendOrganizationRes = SendTo1CByMapping(organizationId, "BtcOrganizationMappingId");
                    if (!sendOrganizationRes.Item1)
                    {
                        throw new Exception("Помилка передачі в 1С. Текст помилки:" + sendOrganizationRes.Item2);
                    }
                }

                (bool, string) sendOrderRes;
                if (accountId != Guid.Empty)
                {
                    sendOrderRes = SendTo1CByMapping(orderId, "BtcOrderMappingId");
                }
                else
                {
                    sendOrderRes = SendTo1CByMapping(orderId, "BtcOrderEmptyAccountMappingId");
                }

                if (sendOrderRes.Item1)//якщо успішна відправка замовлення переходимо до відправки договорів
                {
                    var contactsPersonsCollection = BtcEntityHelperBase.GetEntities("Contact",
                        new Dictionary<string, object>
                        {
                              {"[OrderProduct:BtcContact].Order", orderId}
                        }, new List<string> { "Id", "BtcPINCode" }, UserConnection, false, false);
                    string pinPerson = "";
                    foreach (var contactsPerson in contactsPersonsCollection)
                    {
                        if (contactsPerson != null && contactsPerson.PrimaryColumnValue != default)
                        {
                            pinPerson = contactsPerson.GetTypedColumnValue<string>("BtcPINCode");
                            (bool, string) sendContractRes = SendTo1CByMapping(contactsPerson.PrimaryColumnValue, "BtcContactPersonMappingId", pinPerson);

                            if (!sendContractRes.Item1)
                            {
                                throw new Exception("Помилка передачі в 1С. Текст помилки:" + sendContractRes.Item2);
                            }
                            sendContractRes = GetFrom1CByMapping(pinPerson, "BtcContactPersonMappingId", true);
                            if (!sendContractRes.Item1)
                            {
                                throw new Exception("Помилка прийому з 1С. Текст помилки:" + sendContractRes.Item2);
                            }
                        }
                    }

                    var contractCollection = BtcEntityHelperBase.GetEntities("Contract",
                        new Dictionary<string, object>
                        {
                            { "BtcOrder", orderId }
                        }, new List<string> { "Id", "State" }, UserConnection, false, false);
                    foreach (var contract in contractCollection)
                    {
                        var contractState = contract.GetTypedColumnValue<Guid>("StateId");

                        if (contract != null && contract.PrimaryColumnValue != default && contractState != new Guid("bb08517b-c579-4831-975a-e9e870ccdceb"))
                        {
                            (bool, string) sendContractRes;
                            if (accountId != default)
                            {
                                sendContractRes = SendTo1CByMapping(contract.PrimaryColumnValue, "BtcContractMappingId");
                            }
                            else
                            {
                                sendContractRes = SendTo1CByMapping(contract.PrimaryColumnValue, "BtcContractEmptyAccountMappingId");
                            }

                            if (!sendContractRes.Item1)
                            {
                                throw new Exception("Помилка передачі в 1С. Текст помилки:" + sendContractRes.Item2);
                            }
                        }
                    }
                    var sendOrderTabRes = SendTo1CByMapping(orderId, "BtcOrderTabMappingId");
                    LogManager.GetLogger("1C").Info($"sendOrderTabRes: {sendOrderTabRes}");
                    if (!sendOrderTabRes.Item1)
                    {
                        throw new Exception("Помилка передачі в 1С. Текст помилки:" + sendOrderTabRes.Item2);
                    }
                    var receiptCollection = BtcEntityHelperBase.GetEntities("BtcReceipt",
                          new Dictionary<string, object>
                          {
                              { "BtcOrder", orderId },
                              { "BtcOperationType", new Guid("ccfd3fe2-a7e7-429d-b16e-fd6cc5ceaed1") },
                              { "BtcGuid1C", new RightFilterOperand { ComparisonType = Terrasoft.Core.Entities.FilterComparisonType.IsNull, Value = ""} }
                          }, new List<string> { "Id", "BtcMainReceipt.BtcAccount" }, UserConnection, false, false);
                    foreach (var receipt in receiptCollection)
                    {
                        if (receipt != null && receipt.PrimaryColumnValue != default)
                        {
                            var accountInReceiptId = receipt.GetTypedColumnValue<Guid>("BtcMainReceipt_BtcAccountId");
                            if (accountInReceiptId != default)
                            {
                                (bool, string) sendReceiptRes = SendTo1CByMapping(receipt.PrimaryColumnValue, "BtcReceiptMappingId");
                                if (!sendReceiptRes.Item1)
                                {
                                    throw new Exception("Помилка передачі в 1С. Текст помилки:" + sendReceiptRes.Item2);
                                }
                            }
                            else
                            {
                                (bool, string) sendReceiptRes = SendTo1CByMapping(receipt.PrimaryColumnValue, "BtcReceiptMappingEmptyAccountId");
                                if (!sendReceiptRes.Item1)
                                {
                                    throw new Exception("Помилка передачі в 1С. Текст помилки:" + sendReceiptRes.Item2);
                                }
                            }
                        }
                    }

                }
            }
        }
        catch (Exception ex)
        {
            var newBtcErrorQueue1C = BtcEntityHelperBase.CreateEntity("BtcErrorQueue1C", UserConnection);
            newBtcErrorQueue1C.SetColumnValue("BtcEntityCode", "Order");
            newBtcErrorQueue1C.SetColumnValue("BtcEntityIdentifier", orderId.ToString());
            newBtcErrorQueue1C.SetColumnValue("BtcError", ex.Message);
            newBtcErrorQueue1C.SetColumnValue("BtcName", $"Помилка передачі замовлення: {orderEntity?.GetTypedColumnValue<string>("Number")} Ідентифікатор: {orderId}");
            newBtcErrorQueue1C.SetColumnValue("BtcRecordModifiedById", UserConnection.CurrentUser.ContactId);
            newBtcErrorQueue1C.SetColumnValue("BtcStatusId", new Guid("85fe15f4-6fa4-432d-8b01-db6289092882"));
            newBtcErrorQueue1C.Save(false);
            LogManager.GetLogger("Error").Error("BtcSendOrderTo1CHelper_SendOrderTo1C_Error", ex);
        }
    }

    public (bool, string) SendTo1CByMapping(Guid organizationId, string sysSettingsMapping, string pin = "")
    {
        var mappingId = (Guid)Terrasoft.Core.Configuration.SysSettings.GetValue(UserConnection, sysSettingsMapping);
        if (mappingId == Guid.Empty)
        {
            return (false, $"EmptyMapping_SysSettingsCode: {sysSettingsMapping}");
        }
        var res = Btech.BtcShapingHelper.SetTo1CV2(organizationId, mappingId, UserConnection);
        return (Guid.TryParse(res, out _) || res == pin, res);
    }

    public (bool, string) GetFrom1CByMapping(string id1C, string sysSettingsMapping, bool byPin)
    {
        var mappingId = (Guid)Terrasoft.Core.Configuration.SysSettings.GetValue(UserConnection, sysSettingsMapping);
        if (mappingId == Guid.Empty)
        {
            return (false, $"EmptyMapping_SysSettingsCode: {sysSettingsMapping}");
        }

        var res = byPin ?
            GetFrom1CByPin(mappingId, id1C, UserConnection) :
            Btech.BtcHelper1C.GetSpecific1CFrom1CV2(mappingId, new[] { id1C }, UserConnection);

        if (string.IsNullOrWhiteSpace(res))
        {
            return (false, "Запис не знайдено в 1С.");
        }
        return (Guid.TryParse(res, out _), res);
    }

    public static string GetFrom1CByPin(Guid mappingId, string pin, UserConnection userConnection = null)
    {
        try
        {
            var isEnabledLogs1C = BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcIsEnabledLogs1С", userConnection);
            var oldCulture = userConnection.CurrentUser.SysCultureId;
            if (BtcHelper1C.CultureId == Guid.Empty)
            {
                Guid culture;
                if (BtcSysSettingsHelper.SysSettingExists("BtcIntegrationCulture", userConnection))
                {
                    culture = BtcSysSettingsHelper.GetSysSettingsValue<Guid>("BtcIntegrationCulture", userConnection);
                }
                else
                {
                    culture = new Guid("1A778E3F-0A8E-E111-84A3-00155D054C03"); //ru-Ru
                }
                BtcHelper1C.CultureId = culture;
                userConnection.CurrentUser.SysCultureId = culture;
            }
            else
            {
                userConnection.CurrentUser.SysCultureId = BtcHelper1C.CultureId;
            }
            var newConfig = BtcIntegrationTo1CConnectorHelper.GetConfig(mappingId, userConnection);
            var config = BtcIntegrationTo1CConnectorHelper.GetOldGetDataConfig(newConfig);
            config.WhereParametr.Add("Top", int.MaxValue);
            var queryConditions = new List<string> { $@"ВЫРАЗИТЬ({newConfig.ExternalSearchField} КАК СТРОКА(500)) = ""{pin}""" };
            string preexistingConditions = null;
            if (config.WhereParametr.TryGetValue("Where", out object whereVal))
            {
                preexistingConditions = whereVal as string;
            }
            else
            {
                preexistingConditions = "";
            }
            string res = "None";
            foreach (var queryCondition in queryConditions)
            {
                if (string.IsNullOrWhiteSpace(preexistingConditions))
                {
                    config.WhereParametr["Where"] = queryCondition;
                }
                else
                {
                    config.WhereParametr["Where"] = "(" + preexistingConditions + ") И (" + queryCondition + ")";
                }
                var results = new List<string>();
                res = BtcHelper1C.ReadDate_Main(config, results, newConfig, BtcHelper1C.ProcessRecords);
            }
            if (isEnabledLogs1C)
            {
                LogManager.GetLogger("1C").Info("1c integration finished");
            }
            if (userConnection.CurrentUser.SysCultureId != oldCulture) userConnection.CurrentUser.SysCultureId = oldCulture;
            return res;
        }
        catch (Exception ex)
        {
            LogManager.GetLogger("Error").Error("BtcSendOrderTo1CHelper.GetFrom1CByPin", ex);
            throw;
        }
    }
}
