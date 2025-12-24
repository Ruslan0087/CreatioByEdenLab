namespace Terrasoft.Configuration
{
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Linq;
    using System.Threading.Tasks;
    using Terrasoft.Configuration.Reporting.FastReport;
    using Terrasoft.Core;
    using Terrasoft.Core.Entities;
    using Terrasoft.Core.Factories;
    using Newtonsoft.Json;
    using Btech.Base.Entities;
    using Btech.Base.Log;
    using Btech.Base.NumberConvertors;
    using System.Net.NetworkInformation;
    using global::Common.Logging;

    [DefaultBinding(typeof(IFastReportDataSourceDataProvider), Name = "BtcConsignmentDataProvider")]
    public class BtcConsignmentDataProvider : IFastReportDataSourceDataProvider
    {
        private Guid _entitySchemaUId = new Guid("80294582-06b5-4faa-a85f-3323e5536b71");
        // Название схемы c исходным кодом.
        private readonly string _resourceManagerName = "BtcConsignmentDataProvider";
        private readonly string[] _localizableStringNames = new string[] { };

        private Entity GetOrderEntity(UserConnection userConnection, Guid entitySchemaUId, IEntitySchemaQueryFilterItem filter)
        {
            var entitySchema = userConnection.EntitySchemaManager.GetInstanceByUId(entitySchemaUId);
            EntitySchemaQuery query = new EntitySchemaQuery(entitySchema);
            query.AddAllSchemaColumns();
            query.AddColumn("BtcDateFrom");
            query.AddColumn("Amount");
            query.AddColumn("BtcVATSum");
            query.AddColumn("BtcOrganization.AlternativeName");
            query.AddColumn("BtcOrganization.BtcEDRPOU1");
            query.AddColumn("BtcOrganization.BtcIPN");
            query.AddColumn("BtcOrganization.Phone");

            query.Filters.Add(filter);
            var orderEntities = query.GetEntityCollection(userConnection);

            return orderEntities.First();
        }

        private Entity[] GetVwOrderProductEntities(Entity opportunityEntity, string linkColumnName)
        {
            var opportunityId = opportunityEntity.PrimaryColumnValue;
            var opprotunityProductEntities = BtcEntityHelperBase.GetEntities("OrderProduct"
                , new Dictionary<string, object> { { linkColumnName, opportunityId } }
                , new List<string> { "Id", "BtcNumber", "BtcPeriod", "Product.Name", "Unit.ShortName", "Quantity", "Amount", "BtcVAT.Name" }
                , opportunityEntity.UserConnection, false, false);
            
            return opprotunityProductEntities
                .OrderBy(x => x.GetTypedColumnValue<int>("BtcNumber"))
                .ToArray();
        }

        private IEnumerable<IReadOnlyDictionary<string, object>> GetOrderData(Entity orderEntity)
        {
            try
            {
                Entity organizationEntity = null;
                Entity accountEntity = null;
                Entity organizationBillingInfo = null;
                Entity accountBillingInfo = null;
                Entity organizationLegalAddressEntity = null;
                Entity contractEntity = null;

                Guid accountId = orderEntity.GetTypedColumnValue<Guid>("AccountId");

                organizationEntity = BtcEntityHelperBase.GetEntity("Account", orderEntity.GetTypedColumnValue<Guid>("BtcOrganizationId"),
                    new List<string> { "Id", "BtcIPN", "AlternativeName", "BtcEDRPOU1" }, orderEntity.UserConnection, false, false);

                organizationBillingInfo = BtcEntityHelperBase.GetLastEntity("AccountBillingInfo",
                    new Dictionary<string, object>
                    {
                        { "Account",orderEntity.GetTypedColumnValue<Guid>("BtcOrganizationId")}
                    }, new List<string> { "Id", "BtcAccountNumber", "BtcBank", "BtcTaxSystem",
                        "AccountManager.JobTitle", "AccountManager.Name" }, orderEntity.UserConnection, false, false);
                
                organizationLegalAddressEntity = BtcEntityHelperBase.GetLastEntity("AccountAddress",
                    new Dictionary<string, object>
                    {
                        { "Account", orderEntity.GetTypedColumnValue<Guid>("BtcOrganizationId")},
                        { "AddressType", new Guid("770bf68c-4b6e-df11-b988-001d60e938c6")}
                    }, new List<string> { "Id", "Address", "City.Name", "Zip" }, orderEntity.UserConnection, false, false);

                accountEntity = BtcEntityHelperBase.GetEntity("Account", orderEntity.GetTypedColumnValue<Guid>("AccountId"),
                    new List<string> { "AlternativeName", "BtcEDRPOU1", "Id" },orderEntity.UserConnection, false, false);
                
                accountBillingInfo = BtcEntityHelperBase.GetLastEntity("AccountBillingInfo",
                    new Dictionary<string, object>
                    {
                        { "Account",orderEntity.GetTypedColumnValue<Guid>("AccountId")}
                    }, new List<string> { "Id", "BtcAccountNumber", "BtcBank", "BtcMFO", "BtcTaxSystem" }, orderEntity.UserConnection, false, false);
                
                contractEntity = BtcEntityHelperBase.GetEntity("Contact", orderEntity.GetTypedColumnValue<Guid>("ContactId"),
                    new List<string> {"Id", "Name" }, orderEntity.UserConnection, false, false);

                string payerName = "";

                if (accountEntity != null)
                {
                    payerName = accountEntity.GetTypedColumnValue<string>("AlternativeName");
                }
                else if (contractEntity != null)
                {
                    payerName = contractEntity.GetTypedColumnValue<string>("Name");
                }
                string AmountToStr = Btech.Base.NumberConvertors.BtcNumberToStrConvertorHelper.GetInstance().ConvertNumberToUkrStr((int)orderEntity.GetTypedColumnValue<double>("Amount"));
                string AmountToStrVSPennies = "";
                if (!String.IsNullOrWhiteSpace(AmountToStr))
                {
                    var firstCharAmountToStr = AmountToStr.ToCharArray()[0].ToString().ToUpper();
                    var AmountToStrRemoveFirstChar = firstCharAmountToStr + AmountToStr.Remove(0, 1);
                    string contractAmountToStrToStr = string.Format("{0:0.00}", orderEntity.GetTypedColumnValue<double>("Amount"));
                    AmountToStrVSPennies = AmountToStrRemoveFirstChar + " гривень " + contractAmountToStrToStr.Substring(contractAmountToStrToStr.Length - 2, 2) + " коп.";
                }
                var opporunityCollection = new Collection<Dictionary<string, object>>();
                Dictionary<string, object> columns = new Dictionary<string, object>
                {
                    ["Number"] = orderEntity.GetTypedColumnValue<string>("Number"),
                    ["Amount"] = orderEntity.GetTypedColumnValue<double>("Amount"),
                    ["AmountToStr"] = AmountToStrVSPennies,
                    ["AccountEDRPOU"] = accountEntity?.GetTypedColumnValue<string>("BtcEDRPOU1") ?? "",
                    ["AccountName"] = accountEntity?.GetTypedColumnValue<string>("AlternativeName") ?? "",
                    ["OrganizationName"] = organizationEntity?.GetTypedColumnValue<string>("AlternativeName") ?? "",
                    ["OrganizationAddress"] = organizationLegalAddressEntity?.GetTypedColumnValue<string>("Zip") ?? "" + organizationLegalAddressEntity?.GetTypedColumnValue<string>("City_Name") ?? "" + organizationLegalAddressEntity?.GetTypedColumnValue<string>("Address") ?? "",
                    ["OrganizationEDRPOU"] = organizationEntity?.GetTypedColumnValue<string>("BtcEDRPOU1") ?? "",
                    ["OrganizationIPN"] = organizationEntity?.GetTypedColumnValue<string>("BtcIPN") ?? "",
                    ["AccountInvoiceNumber"] = accountBillingInfo?.GetTypedColumnValue<string>("BtcAccountNumber") ?? "",
                    ["AccountBank"] = accountBillingInfo?.GetTypedColumnValue<string>("BtcBank") ?? "",
                    ["AccountMFO"] = accountBillingInfo?.GetTypedColumnValue<string>("BtcMFO") ?? "",
                    ["AccountTaxationSystem"] = accountBillingInfo?.GetTypedColumnValue<string>("BtcTaxSystem") ?? "",
                    ["OrganizationInvoisNumber"] = organizationBillingInfo?.GetTypedColumnValue<string>("BtcAccountNumber") ?? "",
                    ["OrganizationBank"] = organizationBillingInfo?.GetTypedColumnValue<string>("BtcBank") ?? "",
                    ["OrganizationTaxSystem"] = organizationBillingInfo?.GetTypedColumnValue<string>("BtcTaxSystem") ?? "",
                    ["OrganizationSignatoryPlant"] = organizationBillingInfo?.GetTypedColumnValue<string>("AccountManager_JobTitle") ?? "",
                    ["OrganizationSignatory"] = organizationBillingInfo?.GetTypedColumnValue<string>("AccountManager_Name") ?? "",
                    ["OrganizationPayerName"] = payerName,
                    ["BtcVATSum"] = orderEntity.GetTypedColumnValue<double>("BtcVATSum"),
                    ["BtcDateFrom"] = orderEntity.GetTypedColumnValue<DateTime>("BtcDateFrom")
                };

                opporunityCollection.Add(columns);
                return opporunityCollection;
            }
            catch (Exception ex)
            {
                LogManager.GetLogger("Error").Error("BtcConsignmentDataProvider_GetOrderData", ex);
                return null;
            }

        }

        private IEnumerable<IReadOnlyDictionary<string, object>> GetOrderProductData(Entity[] orderProductEntities)
        {
            var opportunityProductCollection = new Collection<Dictionary<string, object>>();
            int count = 1;
            foreach (var entity in orderProductEntities)
            {
                opportunityProductCollection.Add(new Dictionary<string, object>
                {
                    ["BtcNumber"] = entity.GetTypedColumnValue<int>("BtcNumber"),
                    ["Period"] = entity.GetTypedColumnValue<int>("BtcPeriod"),
                    ["Product"] = entity.GetTypedColumnValue<string>("Product_Name"),
                    ["Unit"] = entity.GetTypedColumnValue<string>("Unit_ShortName"),
                    ["Quantity"] = entity.GetTypedColumnValue<double>("Quantity"),
                    ["Amount"] = entity.GetTypedColumnValue<double>("Amount"),
                    ["BtcVAT"] = entity.GetTypedColumnValue<string>("BtcVAT_Name")
                });

            }

            return opportunityProductCollection;
        }

        private IEntitySchemaQueryFilterItem ExtractFilterFromParameters(UserConnection userConnection, Guid entitySchemaUId, IReadOnlyDictionary<string, object> parameters)
        {
            var managerItem = userConnection.EntitySchemaManager.GetItemByUId(entitySchemaUId);
            return parameters.ExtractEsqFilterFromReportParameters(userConnection, managerItem.Name) ?? throw new Exception();
        }
        // Получить данные.
        public Task<ReportDataDictionary> GetData(UserConnection userConnection, IReadOnlyDictionary<string, object> parameters)
        {
            try
            {
                var filter = ExtractFilterFromParameters(userConnection, _entitySchemaUId, parameters);
                var orderEntity = GetOrderEntity(userConnection, _entitySchemaUId, filter);
                var orderProductEntities = GetVwOrderProductEntities(orderEntity, "Order");

                var orderData = GetOrderData(orderEntity);
                
                var result = new ReportDataDictionary
                {
                    ["OrderData"] = orderData,
                    ["OrderProductData"] = GetOrderProductData(orderProductEntities),

                };
                return Task.FromResult(result);
            }
            catch (Exception ex)
            {
                LogManager.GetLogger("Error").Error("BtcConsignmentDataProvider_GetData", ex);
                return null;
            }
        }
    }
}
