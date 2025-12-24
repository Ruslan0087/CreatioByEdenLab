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
    using global::Common.Logging;

    [DefaultBinding(typeof(IFastReportDataSourceDataProvider), Name = "BtcCalculationDataProvider")]
    public class BtcCalculationDataProvider : IFastReportDataSourceDataProvider
    {
        private Dictionary<Guid, int> differentProduct = new Dictionary<Guid, int> { };
        private double calcAmount = 0;
        private double calcTaxAmount = 0;
        private double calcPriceWithoutVAT = 0;
        private int productCountInOrder = 0;
        private Guid _entitySchemaUId = new Guid("80294582-06b5-4faa-a85f-3323e5536b71");
        // Название схемы c исходным кодом.
        private readonly string _resourceManagerName = "BtcCalculationDataProvider";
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
            var allOpprotunityProductEntities = BtcEntityHelperBase.GetEntities("OrderProduct"
                , new Dictionary<string, object>
                {
                    { linkColumnName, opportunityId },
                }
                , new List<string> {"BtcAddedFromProductSelection", "Currency", "Product.Name", "Unit.ShortName", "BtcVAT.Name","BtcNumberForCalc", "Id", "Product",
                    "Amount","TaxAmount","BtcPriceWithoutVAT","BtcQuantityForCalc", "BtcAmountForCalc", "BtcTacAmountForCalc", "BtcNumberForCalc" }
                , opportunityEntity.UserConnection, false, false);

            var opprotunityProductEntities = BtcEntityHelperBase.GetEntities("OrderProduct"
                , new Dictionary<string, object>
                {
                    { linkColumnName, opportunityId },
                    { "Product.BtcLeadProduct.BtcMainProduct2.BtcMainProductType" , new Guid("99992a76-e28b-49af-b796-1aa068842ed6")}//Семінар
				}
                , new List<string> {"BtcAddedFromProductSelection", "Currency", "Product.Name", "Unit.ShortName", "BtcVAT.Name","BtcNumberForCalc", "Id", "Product",
                    "Amount","TaxAmount","BtcPriceWithoutVAT","BtcQuantityForCalc", "BtcAmountForCalc", "BtcTacAmountForCalc", "BtcNumberForCalc" }
                , opportunityEntity.UserConnection);

            EntityCollection entitiesForDel = new EntityCollection(opportunityEntity.UserConnection, "OrderProduct");
            opprotunityProductEntities.OrderBy(x => x.GetTypedColumnValue<string>("Product_Name"));
            var entityArr = opprotunityProductEntities.ToArray();

            for (int i = 1; i < entityArr.Length; i++)
            {
                if (entityArr[i].GetTypedColumnValue<string>("Product_Name") == opprotunityProductEntities[i - 1].GetTypedColumnValue<string>("Product_Name"))
                {
                    entitiesForDel.Add(entityArr[i]);
                }
                if (i == entityArr.Length - 1)
                {
                    if (opprotunityProductEntities[i].GetTypedColumnValue<string>("Product_Name") == opprotunityProductEntities[i - 1].GetTypedColumnValue<string>("Product_Name"))
                    {
                        entitiesForDel.Add(opprotunityProductEntities[i]);
                    }
                }
            }

            opprotunityProductEntities.RemoveRange(entitiesForDel.ToArray());

            int prodCount = 1;
            foreach (var ordProd in opprotunityProductEntities)
            {
                int productCount = allOpprotunityProductEntities.Where(x => x.GetTypedColumnValue<Guid>("ProductId") == ordProd.GetTypedColumnValue<Guid>("ProductId")).Count();
                productCountInOrder += productCount;
                differentProduct.Add(ordProd.GetTypedColumnValue<Guid>("ProductId"), productCount);
                double productAmount = ordProd.GetTypedColumnValue<double>("Amount") * productCount;
                double productTaxAmount = ordProd.GetTypedColumnValue<double>("TaxAmount") * productCount;
                double btcPriceWithoutVAT = ordProd.GetTypedColumnValue<double>("BtcPriceWithoutVAT") * productCount;
                calcAmount += productAmount;
                calcTaxAmount += productTaxAmount;
                calcPriceWithoutVAT += btcPriceWithoutVAT;
                ordProd.SetColumnValue("BtcQuantityForCalc", productCount);
                ordProd.SetColumnValue("BtcAmountForCalc", productAmount);
                ordProd.SetColumnValue("BtcTacAmountForCalc", productTaxAmount);
                ordProd.SetColumnValue("BtcNumberForCalc", prodCount);
                ordProd.Save(false);
                prodCount++;
            }
            return opprotunityProductEntities.OrderBy(x => x.GetTypedColumnValue<string>("BtcNumberForCalc")).ToArray();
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
                Entity accountLegalAddressEntity = null;
                Entity contractEntity = null;
                Entity organizationCommunication = null;

                Guid accountId = orderEntity.GetTypedColumnValue<Guid>("AccountId");

                organizationEntity = BtcEntityHelperBase.GetEntity("Account", orderEntity.GetTypedColumnValue<Guid>("BtcOrganizationId"), orderEntity.UserConnection);

                organizationBillingInfo = BtcEntityHelperBase.GetLastEntity("AccountBillingInfo",
                    new Dictionary<string, object>
                    {
                    { "Account",orderEntity.GetTypedColumnValue<Guid>("BtcOrganizationId")}
                    }, new List<string> { "Id", "BtcTaxSystem", "BtcAccountNumber", "BtcBank", "AccountManager.JobTitle", "AccountManager.Name" }, orderEntity.UserConnection, false, false);


                organizationLegalAddressEntity = BtcEntityHelperBase.GetLastEntity("AccountAddress",
                    new Dictionary<string, object>
                    {
                    { "Account", orderEntity.GetTypedColumnValue<Guid>("BtcOrganizationId")},
                    { "AddressType", new Guid("770bf68c-4b6e-df11-b988-001d60e938c6")}
                    }, new List<string> { "Id", "Zip", "Address", "City.Name" }, orderEntity.UserConnection, false, false);

                accountEntity = BtcEntityHelperBase.GetEntity("Account", orderEntity.GetTypedColumnValue<Guid>("AccountId"),
                    new List<string> {"Id","BtcEDRPOU1", "AlternativeName"}, orderEntity.UserConnection, false, false);

                accountBillingInfo = BtcEntityHelperBase.GetLastEntity("AccountBillingInfo",
                    new Dictionary<string, object>
                    {
                    { "Account",orderEntity.GetTypedColumnValue<Guid>("AccountId")}
                    }, new List<string> {"Id", "BtcAccountNumber", "BtcMFO", "BtcBank" }, orderEntity.UserConnection, false, false);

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
                string AmountToStr = Btech.Base.NumberConvertors.BtcNumberToStrConvertorHelper.GetInstance().ConvertNumberToUkrStr((int)calcAmount);
                string AmountToStrVSPennies = "";
                if (!String.IsNullOrWhiteSpace(AmountToStr))
                {
                    var firstCharAmountToStr = AmountToStr.ToCharArray()[0].ToString().ToUpper();
                    var AmountToStrRemoveFirstChar = firstCharAmountToStr + AmountToStr.Remove(0, 1);
                    string contractAmountToStrToStr = string.Format("{0:0.00}", calcAmount);
                    AmountToStrVSPennies = AmountToStrRemoveFirstChar + " гривень " + contractAmountToStrToStr.Substring(contractAmountToStrToStr.Length - 2, 2) + " коп.";
                }
                var opporunityCollection = new Collection<Dictionary<string, object>>();
                Dictionary<string, object> columns = new Dictionary<string, object>
                {
                    ["Profitability"] = string.Format("{0:0.00}", calcPriceWithoutVAT * 0.19),
                    ["NumberOfParticipants"] = productCountInOrder,
                    ["Number"] = orderEntity.GetTypedColumnValue<string>("Number"),
                    ["Amount"] = string.Format("{0:0.00}", calcAmount),
                    ["TotalAmount"] = string.Format("{0:0.00}", calcPriceWithoutVAT + (calcAmount * 0.19) + calcTaxAmount),
                    ["AmountToStr"] = AmountToStrVSPennies,
                    ["AccountEDRPOU"] = accountEntity?.GetTypedColumnValue<string>("BtcEDRPOU1") ?? "",
                    ["AccountName"] = accountEntity?.GetTypedColumnValue<string>("AlternativeName") ?? "",
                    ["OrganizationName"] = organizationEntity?.GetTypedColumnValue<string>("AlternativeName") ?? "",
                    ["OrganizationAddress"] = organizationLegalAddressEntity?.GetTypedColumnValue<string>("Zip") ?? "" + organizationLegalAddressEntity?.GetTypedColumnValue<string>("City.Name") ?? "" + organizationLegalAddressEntity?.GetTypedColumnValue<string>("Address") ?? "",
                    ["OrganizationEDRPOU"] = organizationEntity?.GetTypedColumnValue<string>("BtcEDRPOU1") ?? "",
                    ["OrganizationIPN"] = organizationEntity?.GetTypedColumnValue<string>("BtcIPN") ?? "",
                    ["AccountInvoiceNumber"] = accountBillingInfo?.GetTypedColumnValue<string>("BtcAccountNumber") ?? "",
                    ["AccountBank"] = accountBillingInfo?.GetTypedColumnValue<string>("BtcBank") ?? "",
                    ["AccountMFO"] = accountBillingInfo?.GetTypedColumnValue<string>("BtcMFO") ?? "",
                    ["AccountTaxationSystem"] = organizationBillingInfo?.GetTypedColumnValue<string>("BtcTaxSystem") ?? "",
                    ["OrganizationInvoisNumber"] = organizationBillingInfo?.GetTypedColumnValue<string>("BtcAccountNumber") ?? "",
                    ["OrganizationBank"] = organizationBillingInfo?.GetTypedColumnValue<string>("BtcBank") ?? "",
                    ["OrganizationSignatoryPlant"] = organizationBillingInfo?.GetTypedColumnValue<string>("AccountManager_JobTitle") ?? "",
                    ["OrganizationSignatory"] = organizationBillingInfo?.GetTypedColumnValue<string>("AccountManager_Name") ?? "",
                    ["OrganizationPayerName"] = payerName,
                    ["BtcVATSum"] = string.Format("{0:0.00}", calcTaxAmount),
                    ["BtcDateFrom"] = orderEntity.GetTypedColumnValue<DateTime>("BtcDateFrom")

                };

                opporunityCollection.Add(columns);
                return opporunityCollection;
            }
            catch (Exception ex)
            {
                LogManager.GetLogger("Error").Error("BtcCalculationDataProvider_GetOrderData", ex);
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
                    ["BtcNumber"] = entity.GetTypedColumnValue<int>("BtcNumberForCalc"),
                    ["Product"] = entity.GetTypedColumnValue<string>("Product_Name"),
                    ["Unit"] = entity.GetTypedColumnValue<string>("Unit_ShortName"),
                    ["Quantity"] = entity.GetTypedColumnValue<int>("BtcQuantityForCalc"),
                    ["Amount"] = string.Format("{0:0.00}", entity.GetTypedColumnValue<double>("BtcAmountForCalc")),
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
                LogManager.GetLogger("Error").Error("BtcCalculationDataProvider_GetData", ex);
                return null;
            }
        }
    }
}
