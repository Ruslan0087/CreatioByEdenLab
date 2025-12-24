using Btech.Base.Entities;
using global::Common.Logging;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Terrasoft.Configuration.Reporting.FastReport;
using Terrasoft.Core;
using Terrasoft.Core.Entities;
using Terrasoft.Core.Factories;

namespace Terrasoft.Configuration
{
    [DefaultBinding(typeof(IFastReportDataSourceDataProvider), Name = "BtcInvoiceDataProvider")]
    public class BtcInvoiceDataProvider : IFastReportDataSourceDataProvider
    {
        private readonly Guid _entitySchemaUId = new Guid("80294582-06b5-4faa-a85f-3323e5536b71");

        private Entity GetOrderEntity(UserConnection userConnection, Guid entitySchemaUId, IEntitySchemaQueryFilterItem filter)
        {
            var entitySchema = userConnection.EntitySchemaManager.GetInstanceByUId(entitySchemaUId);
            var query = new EntitySchemaQuery(entitySchema);
            query.AddAllSchemaColumns();
            query.AddColumn("BtcDateFrom");
            query.AddColumn("Amount");
            query.AddColumn("BtcVATSum");
            query.AddColumn("BtcOrganization.AlternativeName");
            query.AddColumn("BtcOrganization.BtcEDRPOU1");
            query.AddColumn("BtcOrganization.BtcIPN");
            query.AddColumn("BtcOrganization.Phone");
            query.AddColumn("BtcStatusGL.Name");

            query.Filters.Add(filter);
            var orderEntities = query.GetEntityCollection(userConnection);

            return orderEntities.First();
        }

        private Entity[] GetVwOrderProductEntities(Entity opportunityEntity, string linkColumnName)
        {
            var opportunityId = opportunityEntity.PrimaryColumnValue;
            var opprotunityProductEntities = BtcEntityHelperBase.GetEntities("OrderProduct"
                , new Dictionary<string, object> {
                        {
                            linkColumnName,
                            opportunityId
                        },
                        {
                            "BtcProductType",
                            new RightFilterOperand
                            {
                                ComparisonType = FilterComparisonType.NotEqual,
                                Value = "2ab8536b-775f-4729-9757-233bc77a5fe3"
                            }
                        }
                    }
                , new List<string> {"Id", "BtcNumber", "Product.Name", "Unit.ShortName", "Quantity", "Amount",
                    "BtcDateStart", "BtcDateFinish", "BtcPeriod", "BtcVAT.Name", "BtcVAT.BtcVATValue", "BtcPriceWithoutVAT", "TaxAmount", "BtcInterval" }
                , opportunityEntity.UserConnection, false, false);

            return opprotunityProductEntities
                .OrderBy(x => x.GetTypedColumnValue<int>("BtcNumber"))
                .ToArray();
        }

        private IEnumerable<IReadOnlyDictionary<string, object>> GetOrderData(Entity orderEntity)
        {
            try
            {
                var organizationEntity = BtcEntityHelperBase.GetEntity("Account", orderEntity.GetTypedColumnValue<Guid>("BtcOrganizationId"),
                    new List<string> { "Id", "BtcEDRPOU1", "BtcIPN", "AlternativeName", "BtcFullName" }, orderEntity.UserConnection, false, false);

                var organizationBillingInfo = BtcEntityHelperBase.GetEntity("AccountBillingInfo", orderEntity.GetTypedColumnValue<Guid>("BtcOurDetailsId"),
                    new List<string> {"Id","BtcAccountNumber", "BtcBank", "AccountManager.JobTitle", "AccountManager.Name",
                        "BtcTaxSystem", "BtcMFO", "BtcDieNaPidstavi" }, orderEntity.UserConnection, false, false);

                var organizationLegalAddressEntity = BtcEntityHelperBase.GetLastEntity("AccountAddress",
                    new Dictionary<string, object>
                    {
                        { "Account", orderEntity.GetTypedColumnValue<Guid>("BtcOrganizationId")},
                        { "AddressType", new Guid("770bf68c-4b6e-df11-b988-001d60e938c6")}
                    }, new List<string> { "Id", "Address", "Zip", "City.Name" }, orderEntity.UserConnection, false, false);

                var accountEntity = BtcEntityHelperBase.GetEntity("Account", orderEntity.GetTypedColumnValue<Guid>("AccountId"),
                    new List<string> { "Id", "BtcFullName", "BtcEDRPOU1", "AlternativeName" }, orderEntity.UserConnection, false, false);

                var accountBillingInfo = BtcEntityHelperBase.GetLastEntity("AccountBillingInfo",
                    new Dictionary<string, object>
                    {
                        { "Account",orderEntity.GetTypedColumnValue<Guid>("AccountId")}
                    }, new List<string> { "Id", "BtcAccountNumber", "BtcBank", "BtcMFO", "BtcTaxSystem" }, orderEntity.UserConnection, false, false);

                var contractEntity = BtcEntityHelperBase.GetEntity("Contact", orderEntity.GetTypedColumnValue<Guid>("ContactId"),
                    new List<string> { "Id", "Name" }, orderEntity.UserConnection, false, false);

                var payerName = "";

                if (accountEntity != null)
                {
                    payerName = accountEntity.GetTypedColumnValue<string>("BtcFullName");
                }
                else if (contractEntity != null)
                {
                    payerName = contractEntity.GetTypedColumnValue<string>("Name");
                }
                var AmountToStr = Btech.Base.NumberConvertors.BtcNumberToStrConvertorHelper.GetInstance().ConvertNumberToUkrStr((int)orderEntity.GetTypedColumnValue<double>("Amount"));
                var AmountToStrVSPennies = "";
                var orgZip = organizationLegalAddressEntity?.GetTypedColumnValue<string>("Zip") ?? "";
                var orgCity = organizationLegalAddressEntity?.GetTypedColumnValue<string>("City_Name") ?? "";
                var orgAddress = organizationLegalAddressEntity?.GetTypedColumnValue<string>("Address") ?? "";
                var fullOrgAddress = orgZip + ", " + orgCity + ", " + orgAddress;
                if (!String.IsNullOrWhiteSpace(AmountToStr))
                {
                    var firstCharAmountToStr = AmountToStr.ToCharArray()[0].ToString().ToUpper();
                    var AmountToStrRemoveFirstChar = firstCharAmountToStr + AmountToStr.Remove(0, 1);
                    var contractAmountToStrToStr = string.Format("{0:0.00}", orderEntity.GetTypedColumnValue<double>("Amount"));
                    AmountToStrVSPennies = AmountToStrRemoveFirstChar + " гривень " + contractAmountToStrToStr.Substring(contractAmountToStrToStr.Length - 2, 2) + " коп.";
                }
                var BtcVATSumStr = Btech.Base.NumberConvertors.BtcNumberToStrConvertorHelper.GetInstance().ConvertNumberToUkrStr((int)orderEntity.GetTypedColumnValue<double>("BtcVATSum"));
                var BtcVATSumStrVSPennies = "";
                if (!string.IsNullOrWhiteSpace(BtcVATSumStr))
                {
                    var firstCharBtcVATSumStr = BtcVATSumStr.ToCharArray()[0].ToString().ToUpper();
                    var BtcVATSumStrRemoveFirstChar = firstCharBtcVATSumStr + BtcVATSumStr.Remove(0, 1);
                    var contractBtcVATSumStrToStr = string.Format("{0:0.00}", orderEntity.GetTypedColumnValue<double>("Amount"));
                    BtcVATSumStrVSPennies = BtcVATSumStrRemoveFirstChar + " гривень " + contractBtcVATSumStrToStr.Substring(contractBtcVATSumStrToStr.Length - 2, 2) + " коп.";
                }

                var BtcSummWithoutVATStr = Btech.Base.NumberConvertors.BtcNumberToStrConvertorHelper.GetInstance().ConvertNumberToUkrStr((int)orderEntity.GetTypedColumnValue<double>("BtcSummWithoutVAT"));
                var BtcSummWithoutVATStrVSPennies = "";
                if (!string.IsNullOrWhiteSpace(BtcSummWithoutVATStr))
                {
                    var firstCharBtcSummWithoutVATStr = BtcSummWithoutVATStr.ToCharArray()[0].ToString().ToUpper();
                    var BtcSummWithoutVATStrRemoveFirstChar = firstCharBtcSummWithoutVATStr + BtcSummWithoutVATStr.Remove(0, 1);
                    var contractBtcSummWithoutVATStrToStr = $"{orderEntity.GetTypedColumnValue<double>("Amount"):0.00}";
                    BtcSummWithoutVATStrVSPennies = BtcSummWithoutVATStrRemoveFirstChar + " гривень " + contractBtcSummWithoutVATStrToStr.Substring(contractBtcSummWithoutVATStrToStr.Length - 2, 2) + " коп.";
                }

                var btcVATSumValue = orderEntity.GetTypedColumnValue<double>("BtcVATSum");
                var btcVATSumSrt = btcVATSumValue != default ? $"{btcVATSumValue:0.00}" : "";

                var opporunityCollection = new Collection<Dictionary<string, object>>();
                var columns = new Dictionary<string, object>
                {
                    ["BtcDateGaranty"] = orderEntity.GetTypedColumnValue<DateTime>("BtcDateGaranty"),
                    ["Number"] = orderEntity.GetTypedColumnValue<string>("Number"),
                    ["Amount"] = string.Format("{0:0.00}", orderEntity.GetTypedColumnValue<double>("Amount")),
                    ["AmountToStr"] = AmountToStrVSPennies,
                    ["AccountEDRPOU"] = accountEntity?.GetTypedColumnValue<string>("BtcEDRPOU1") ?? "",
                    ["AccountName"] = accountEntity?.GetTypedColumnValue<string>("BtcFullName") ?? "",
                    ["OrganizationName"] = organizationEntity?.GetTypedColumnValue<string>("BtcFullName") ?? "",
                    ["OrganizationAddress"] = fullOrgAddress,
                    ["OrganizationEDRPOU"] = organizationEntity?.GetTypedColumnValue<string>("BtcEDRPOU1") ?? "",
                    ["OrganizationIPN"] = organizationEntity?.GetTypedColumnValue<string>("BtcIPN") ?? "",
                    ["AccountInvoiceNumber"] = accountBillingInfo?.GetTypedColumnValue<string>("BtcAccountNumber") ?? "",
                    ["AccountBank"] = accountBillingInfo?.GetTypedColumnValue<string>("BtcBank") ?? "",
                    ["AccountMFO"] = accountBillingInfo?.GetTypedColumnValue<string>("BtcMFO") ?? "",
                    ["AccountTaxationSystem"] = accountBillingInfo?.GetTypedColumnValue<string>("BtcTaxSystem") ?? "",
                    ["OrganizationInvoisNumber"] = organizationBillingInfo?.GetTypedColumnValue<string>("BtcAccountNumber") ?? "",
                    ["OrganizationBank"] = organizationBillingInfo?.GetTypedColumnValue<string>("BtcBank") ?? "",
                    ["OrganizationSignatoryPlant"] = organizationBillingInfo?.GetTypedColumnValue<string>("AccountManager_JobTitle") ?? "",
                    ["OrganizationSignatory"] = organizationBillingInfo?.GetTypedColumnValue<string>("AccountManager_Name") ?? "",
                    ["OrganizationPayerName"] = payerName,
                    ["OrganizationTaxationSystem"] = organizationBillingInfo?.GetTypedColumnValue<string>("BtcTaxSystem") ?? "",
                    ["OrganizationMFO"] = organizationBillingInfo?.GetTypedColumnValue<string>("BtcMFO") ?? "",
                    ["OrganizationActsOnBasis"] = organizationBillingInfo?.GetTypedColumnValue<string>("BtcDieNaPidstavi") ?? "",
                    ["BtcVATSum"] = btcVATSumSrt,
                    ["BtcVATSumStr"] = BtcVATSumStrVSPennies,
                    ["BtcSummWithoutVAT"] = string.Format("{0:0.00}", orderEntity.GetTypedColumnValue<double>("BtcSummWithoutVAT")),
                    ["BtcSummWithoutVATStr"] = BtcSummWithoutVATStrVSPennies,
                    ["BtcDateFrom"] = orderEntity.GetTypedColumnValue<DateTime>("BtcDateFrom")
                };

                opporunityCollection.Add(columns);
                return opporunityCollection;
            }
            catch (Exception ex)
            {
                LogManager.GetLogger("Error").Error("BtcInvoiceDataProvider_GetOrderData", ex);
                return null;
            }

        }

        private IEnumerable<IReadOnlyDictionary<string, object>> GetOrderProductData(Entity[] orderProductEntities)
        {
            var opportunityProductCollection = new Collection<Dictionary<string, object>>();
            foreach (var entity in orderProductEntities)
            {
                var vatToStr = "";
                if (entity.GetTypedColumnValue<int>("BtcVAT_BtcVATValue") == 20)
                {
                    vatToStr = "в т.ч. ПДВ 20%";
                }
                if (entity.GetTypedColumnValue<string>("BtcVAT_Name") == "Без ПДВ")
                {
                    vatToStr = "ПДВ немає";
                }
                if (entity.GetTypedColumnValue<string>("BtcVAT_Name") == "0%")
                {
                    vatToStr = "Без ПДВ";
                }

                opportunityProductCollection.Add(new Dictionary<string, object>
                {
                    ["BtcNumber"] = entity.GetTypedColumnValue<int>("BtcNumber"),
                    ["Product"] = entity.GetTypedColumnValue<string>("Product_Name"),
                    ["Unit"] = entity.GetTypedColumnValue<string>("Unit_ShortName"),
                    ["Quantity"] = entity.GetTypedColumnValue<double>("Quantity"),
                    ["Amount"] = string.Format("{0:0.00}", entity.GetTypedColumnValue<double>("Amount")),
                    ["BtcVAT"] = vatToStr,
                    ["BtcDateStart"] = entity.GetTypedColumnValue<DateTime>("BtcDateStart"),
                    ["BtcDateFinish"] = entity.GetTypedColumnValue<DateTime>("BtcDateFinish"),
                    ["BtcPeriod"] = entity.GetTypedColumnValue<int>("BtcPeriod"),
                    ["BtcPriceWithoutVAT"] = string.Format("{0:0.00}", entity.GetTypedColumnValue<double>("BtcPriceWithoutVAT")),
                    ["TaxAmount"] = string.Format("{0:0.00}", entity.GetTypedColumnValue<double>("TaxAmount")),
                    ["BtcInterval"] = entity.GetTypedColumnValue<int>("BtcInterval")
                });

            }

            return opportunityProductCollection;
        }

        private IEntitySchemaQueryFilterItem ExtractFilterFromParameters(UserConnection userConnection, Guid entitySchemaUId, IReadOnlyDictionary<string, object> parameters)
        {
            var managerItem = userConnection.EntitySchemaManager.GetItemByUId(entitySchemaUId);
            return parameters.ExtractEsqFilterFromReportParameters(userConnection, managerItem.Name) ?? throw new Exception();
        }

        private string GetExplanation(Entity[] orderProductEntities)
        {
            var entity = orderProductEntities.FirstOrDefault();
            if (entity is null)
            {
                return string.Empty;
            }

            var explanation = string.Empty;
            if (entity.GetTypedColumnValue<int>("BtcVAT_BtcVATValue") == 20)
            {
                explanation = "";
            }
            if (entity.GetTypedColumnValue<string>("BtcVAT_Name") == "Без ПДВ")
            {
                explanation = "* Пільга згідно з ПКУ (розділ V, ст.197, п.197.1, пп. 197.1.25)";
            }
            if (entity.GetTypedColumnValue<string>("BtcVAT_Name") == "Не ПДВ")
            {
                explanation = "* Не об'єкт ПДВ згідно пп. 196.1.6 ПКУ";
            }

            return explanation;
        }

        private string GetFormatVAT(Entity[] orderProductEntities)
        {
            var entity = orderProductEntities.FirstOrDefault();
            if (entity is null)
            {
                return string.Empty;
            }

            var vat = string.Empty;
            if (entity.GetTypedColumnValue<int>("BtcVAT_BtcVATValue") == 20)
            {
                vat = "";
            }
            if (entity.GetTypedColumnValue<string>("BtcVAT_Name") == "Без ПДВ")
            {
                vat = "Без ПДВ*";
            }
            if (entity.GetTypedColumnValue<string>("BtcVAT_Name") == "Не ПДВ")
            {
                vat = "Не ПДВ*";
            }

            return vat;
        }

        private IEnumerable<IReadOnlyDictionary<string, object>> GetMacrosData(Entity[] orderProductEntities)
        {
            var macrosData = new Collection<Dictionary<string, object>>
            {
                new Dictionary<string, object>
                {
                    ["VAT"] = GetFormatVAT(orderProductEntities),
                    ["Explanation"] = GetExplanation(orderProductEntities)
                }
            };

            return macrosData;
        }


        public Task<ReportDataDictionary> GetData(UserConnection userConnection, IReadOnlyDictionary<string, object> parameters)
        {
            try
            {
                var filter = ExtractFilterFromParameters(userConnection, _entitySchemaUId, parameters);
                var orderEntity = GetOrderEntity(userConnection, _entitySchemaUId, filter);
                var orderProductEntities = GetVwOrderProductEntities(orderEntity, "Order");

                var orderData = GetOrderData(orderEntity);
                var orderProductData = GetOrderProductData(orderProductEntities);

                var result = new ReportDataDictionary
                {
                    ["OrderData"] = orderData,
                    ["OrderProductData"] = orderProductData,
                    ["MacrosData"] = GetMacrosData(orderProductEntities)
                };

                return Task.FromResult(result);
            }
            catch (Exception ex)
            {
                LogManager.GetLogger("Error").Error("BtcInvoiceDataProvider_GetData", ex);
                return Task.FromResult(new ReportDataDictionary());
            }
        }
    }
}
