using Btech.Base.Entities;
using Common.Logging;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Terrasoft.Configuration.Reporting.FastReport;
using Terrasoft.Core;
using Terrasoft.Core.Entities;
using Terrasoft.Core.Factories;

// ReSharper disable once CheckNamespace
namespace Terrasoft.Configuration
{
    [DefaultBinding(typeof(IFastReportDataSourceDataProvider), Name = "BtcSubscriptionContractDataProvider")]
    public class BtcSubscriptionContractDataProvider : IFastReportDataSourceDataProvider
    {
        private readonly ILog _logger = LogManager.GetLogger<BtcSubscriptionContractDataProvider>();
        private static readonly Guid _entitySchemaUId = new Guid("897be3e4-0333-467d-88e2-b7a945c0d810");
        private static readonly Guid _legalAddressTypeId = new Guid("770bf68c-4b6e-df11-b988-001d60e938c6");
        private static readonly Guid _primaryPhoneCommunicationTypeId = new Guid("6a3fb10c-67cc-df11-9b2a-001d60e938c6");
        private static readonly Guid _primaryEmailCommunicationTypeId = new Guid("3f2d0f43-eab9-4025-8a87-6936abe598fd");
        private int _maxInterval;

        public Task<ReportDataDictionary> GetData(UserConnection userConnection, IReadOnlyDictionary<string, object> parameters)
        {
            try
            {
                var filter = ExtractFilterFromParameters(userConnection, _entitySchemaUId, parameters);
                var contractEntity = GetOrderEntity(userConnection, _entitySchemaUId, filter);
                var orderProductEntities = GetVwOrderProductEntities(userConnection, contractEntity, "Contract");
                _maxInterval = orderProductEntities.Any()
                    ? orderProductEntities.Max(x => x.GetTypedColumnValue<int>("BtcInterval"))
                    : default;

                var contractData = GetContractData(userConnection, contractEntity);
                
                var result = new ReportDataDictionary
                {
                    ["ContractData"] = contractData,
                    ["OrderProductData"] = GetOrderProductData(orderProductEntities)

                };

                return Task.FromResult(result);
            }
            catch (Exception ex)
            {
                _logger.Warn("Error during getting data for printable", ex);
                return Task.FromResult(new ReportDataDictionary
                {
                    ["ContractData"] = Enumerable.Empty<IReadOnlyDictionary<string, object>>(),
                    ["OrderProductData"] = Enumerable.Empty<IReadOnlyDictionary<string, object>>()
                });
            }
        }

        private static Entity GetOrderEntity(UserConnection userConnection, Guid entitySchemaUId, IEntitySchemaQueryFilterItem filter)
        {
            var entitySchema = userConnection.EntitySchemaManager.GetInstanceByUId(entitySchemaUId);
            var query = new EntitySchemaQuery(entitySchema);
            query.AddAllSchemaColumns();
            query.AddColumn("EndDate");
            query.AddColumn("StartDate");
            query.AddColumn("BtcSumm");
            query.AddColumn("OurCompany.AlternativeName");
            query.AddColumn("OurCompany.BtcEDRPOU1");
            query.AddColumn("OurCompany.BtcIPN");
            query.AddColumn("OurCompany.Phone");

            query.Filters.Add(filter);
            var orderEntities = query.GetEntityCollection(userConnection);

            return orderEntities.First();
        }

        private static Entity[] GetVwOrderProductEntities(
            UserConnection userConnection, Entity opportunityEntity, string linkColumnName)
        {
            var opportunityId = opportunityEntity.PrimaryColumnValue;
            var orderId = opportunityEntity.GetTypedColumnValue<Guid>("BtcOrderId");
            var opportunityProductEntities = BtcEntityHelperBase.GetEntities("OrderProduct"
                , new Dictionary<string, object>
                {
                    { linkColumnName, opportunityId },
                    {"Order", orderId}
                }
                , new List<string> { "Id","BtcAddedFromProductSelection", "Currency", "BtcNumber", "Product.Name", "BtcPeriod", "BtcInterval", "Unit.ShortName",
                    "Quantity", "Amount", "BtcVAT.Name", "Product.BtcLeadProduct.URL", "BtcDateStart", "BtcDateFinish" }
                , userConnection, false, false);

            return opportunityProductEntities
                .OrderBy(x => x.GetTypedColumnValue<int>("BtcNumber"))
                .ToArray();
        }

        private IEnumerable<IReadOnlyDictionary<string, object>> GetContractData(
            UserConnection userConnection,
            Entity contractEntity)
        {
            var supplierBillingInfoId = contractEntity.GetTypedColumnValue<Guid>("SupplierBillingInfoId");
            var supplierBillingInfo = supplierBillingInfoId != default
                ? FetchAccountBillingInfo(
                    userConnection,
                    new Dictionary<string, object>
                    {
                        { "Id", supplierBillingInfoId }
                    })
                : null;

            var organizationEntity = BtcEntityHelperBase.GetEntity("Account", contractEntity.GetTypedColumnValue<Guid>("OurCompanyId"),
                new List<string> {"Id", "BtcFullName", "BtcEDRPOU1", "BtcIPN", "Phone" }, userConnection);
            var organizationBillingInfo = supplierBillingInfo ?? FetchAccountBillingInfo(userConnection,
                new Dictionary<string, object>
                {
                    { "Account", contractEntity.GetTypedColumnValue<Guid>("OurCompanyId") }
                });

            var organizationLegalAddressEntity = BtcEntityHelperBase.GetLastEntity("AccountAddress",
                new Dictionary<string, object>
                {
                    { "Account", contractEntity.GetTypedColumnValue<Guid>("OurCompanyId") },
                    { "AddressType", _legalAddressTypeId }
                }, new List<string> {"Id", "City.Name", "Address", "Zip" }, userConnection, false, false);

            var organizationCommunication = BtcEntityHelperBase.GetLastEntity("AccountCommunication",
                new Dictionary<string, object>
                {
                    { "Account", contractEntity.GetTypedColumnValue<Guid>("OurCompanyId")},
                    { "CommunicationType", new Guid("3f2d0f43-eab9-4025-8a87-6936abe598fd")}
                }, new List<string> {"Id", "Number" }, userConnection, false, false);

            var customerBillingInfoId = contractEntity.GetTypedColumnValue<Guid>("CustomerBillingInfoId");
            var customerBillingInfo = customerBillingInfoId != default
                ? FetchAccountBillingInfo(
                    userConnection,
                    new Dictionary<string, object>
                    {
                        { "Id", customerBillingInfoId }
                    })
                : null;

            var accountId = contractEntity.GetTypedColumnValue<Guid>("AccountId");
            var accountEntity = accountId == default
                ? null
                : BtcEntityHelperBase.GetEntity("Account",
                    accountId,
                    new List<string>
                    {
                        "Id",
                        "BtcFullName",
                        "BtcEDRPOU1",
                        "BtcIPN",
                        "EdlRegistrationDate",
                        "EdlRegistrationNumber",
                        "BtcCodePDV",
                        "Address"
                    },
                    userConnection,
                    false,
                    false);

            var contactEntity = BtcEntityHelperBase.GetEntity("Contact", contractEntity.GetTypedColumnValue<Guid>("BtcContactId"),
                new List<string> {"Id", "Name"}, userConnection, false, false);
            var payerName = string.Empty;

            if (accountEntity != null)
            {
                payerName = accountEntity.GetTypedColumnValue<string>("BtcFullName");
            }
            else if (contactEntity != null)
            {
                payerName = contactEntity.GetTypedColumnValue<string>("Name");
            }
            
            var pdvSumm = Btech.Base.NumberConvertors.BtcNumberToStrConvertorHelper.GetInstance()
                .ConvertNumberToUkrStr((int)contractEntity.GetTypedColumnValue<double>("BtcPDVSumm"));
            var amountContractToStr = Btech.Base.NumberConvertors.BtcNumberToStrConvertorHelper.GetInstance()
                .ConvertNumberToUkrStr((int)contractEntity.GetTypedColumnValue<double>("BtcSumm"));
            var paymentAmount1 = Btech.Base.NumberConvertors.BtcNumberToStrConvertorHelper.GetInstance()
                .ConvertNumberToUkrStr((int)contractEntity.GetTypedColumnValue<double>("BtcPayment1"));
            var paymentAmount2 = Btech.Base.NumberConvertors.BtcNumberToStrConvertorHelper.GetInstance()
                .ConvertNumberToUkrStr((int)contractEntity.GetTypedColumnValue<double>("BtcPayment2"));
            var paymentAmount3 = Btech.Base.NumberConvertors.BtcNumberToStrConvertorHelper.GetInstance()
                .ConvertNumberToUkrStr((int)contractEntity.GetTypedColumnValue<double>("BtcPayment3"));
            var paymentInInstallmentsAmount1Str = string.Empty;
            var paymentInInstallmentsAmount2Str = string.Empty;
            var paymentInInstallmentsAmount3Str = string.Empty;
            var pdvSummToStr = string.Empty;
            var AmountContractToStr = string.Empty;
            if (!string.IsNullOrWhiteSpace(paymentAmount1))
            {
                var firstCharPaymentAmount1 = paymentAmount1.ToCharArray()[0].ToString().ToUpper();
                var paymentAmount1RemoveFirstChar = firstCharPaymentAmount1 + paymentAmount1.Remove(0, 1);
                var contractPaymentAmount1ToStr =
                    $"{contractEntity.GetTypedColumnValue<double>("BtcPayment1"):0.00}";
                paymentInInstallmentsAmount1Str = paymentAmount1RemoveFirstChar + " гривень " +
                    contractPaymentAmount1ToStr.Substring(contractPaymentAmount1ToStr.Length - 2, 2) + " коп.";
            }
            if (!string.IsNullOrWhiteSpace(paymentAmount2))
            {
                var firstCharPaymentAmount2 = paymentAmount2.ToCharArray()[0].ToString().ToUpper();
                var paymentAmount2RemoveFirstChar = firstCharPaymentAmount2 + paymentAmount2.Remove(0, 1);
                var contractPaymentAmount2ToStr =
                    $"{contractEntity.GetTypedColumnValue<double>("BtcPayment2"):0.00}";
                paymentInInstallmentsAmount2Str = paymentAmount2RemoveFirstChar + " гривень " +
                    contractPaymentAmount2ToStr.Substring(contractPaymentAmount2ToStr.Length - 2, 2) + " коп.";
            }
            if (!string.IsNullOrWhiteSpace(paymentAmount3))
            {
                var firstCharPaymentAmount3 = paymentAmount3.ToCharArray()[0].ToString().ToUpper();
                var paymentAmount3RemoveFirstChar = firstCharPaymentAmount3 + paymentAmount3.Remove(0, 1);
                var contractPaymentAmount3ToStr =
                    $"{contractEntity.GetTypedColumnValue<double>("BtcPayment3"):0.00}";
                paymentInInstallmentsAmount3Str = paymentAmount3RemoveFirstChar + " гривень " +
                    contractPaymentAmount3ToStr.Substring(contractPaymentAmount3ToStr.Length - 2, 2) + " коп.";
            }
            if (!string.IsNullOrWhiteSpace(pdvSumm))
            {
                var firstCharPDVSumm = pdvSumm.ToCharArray()[0].ToString().ToUpper();
                var pdvSummRemoveFirstChar = firstCharPDVSumm + pdvSumm.Remove(0, 1);
                var contractPDVSummToStr = $"{contractEntity.GetTypedColumnValue<double>("BtcPDVSumm"):0.00}";
                pdvSummToStr = pdvSummRemoveFirstChar + " гривень " +
                    contractPDVSummToStr.Substring(contractPDVSummToStr.Length - 2, 2) + " коп.";
            }
            if (!string.IsNullOrWhiteSpace(amountContractToStr))
            {
                var firstChar = amountContractToStr.ToCharArray()[0].ToString().ToUpper();
                var amountRemoveFirstChar = firstChar + amountContractToStr.Remove(0, 1);
                var contractSummToStr = $"{contractEntity.GetTypedColumnValue<double>("BtcSumm"):0.00}";
                AmountContractToStr = amountRemoveFirstChar + " гривень " +
                    contractSummToStr.Substring(contractSummToStr.Length - 2, 2) + " коп.";
            }
            var cityName = organizationLegalAddressEntity?.GetTypedColumnValue<string>("City_Name") ?? string.Empty;
            var address = organizationLegalAddressEntity?.GetTypedColumnValue<string>("Address") ?? string.Empty;
            var zip = organizationLegalAddressEntity?.GetTypedColumnValue<string>("Zip") ?? string.Empty;
            var organizationAddress = zip + ", " + cityName + " " + address;
            
            var btcPaymentDate = DateTime.MinValue;
            if (contractEntity.GetTypedColumnValue<DateTime>("BtcPaymentDatePostoplata") != default)
            {
                btcPaymentDate = contractEntity.GetTypedColumnValue<DateTime>("BtcPaymentDatePostoplata");
            }
            else if (contractEntity.GetTypedColumnValue<DateTime>("BtcPaymentDateAvans") != default)
            {
                btcPaymentDate = contractEntity.GetTypedColumnValue<DateTime>("BtcPaymentDateAvans");
            }

            var summWithoutPdv = Btech.Base.NumberConvertors.BtcNumberToStrConvertorHelper.GetInstance()
                .ConvertNumberToUkrStr((int)contractEntity.GetTypedColumnValue<double>("BtcSummWithoutPDV"));
            var summWithoutPdvStr = string.Empty;
            if (!string.IsNullOrWhiteSpace(summWithoutPdv))
            {
                var firstCharSummWithoutPDV = summWithoutPdv.ToCharArray()[0].ToString().ToUpper();
                var SummWithoutPDVRemoveFirstChar = firstCharSummWithoutPDV + summWithoutPdv.Remove(0, 1);
                var contractSummWithoutPDVStr =
                    $"{contractEntity.GetTypedColumnValue<double>("BtcSummWithoutPDV"):0.00}";
                summWithoutPdvStr = SummWithoutPDVRemoveFirstChar + " гривень " +
                    contractSummWithoutPDVStr.Substring(contractSummWithoutPDVStr.Length - 2, 2) + " коп.";
            }

            var organizationRegistrationDate = organizationEntity?.GetTypedColumnValue<DateTime>("EdlRegistrationDate");

            var opportunityCollection = new Collection<Dictionary<string, object>>();
            var columns = new Dictionary<string, object>
            {
                ["SummWithoutPDVStr"] = summWithoutPdvStr,
                ["SummWithoutPDV"] = $"{contractEntity.GetTypedColumnValue<double>("BtcSummWithoutPDV"):0.00}",
                ["PaymentInInstallmentsAmount1Str"] = paymentInInstallmentsAmount1Str,
                ["PaymentInInstallmentsAmount2Str"] = paymentInInstallmentsAmount2Str,
                ["PaymentInInstallmentsAmount3Str"] = paymentInInstallmentsAmount3Str,
                ["PaymentDatePostoplata"] = btcPaymentDate,
                ["PDVSummToStr"] = pdvSummToStr,
                ["PDVSumm"] = $"{contractEntity.GetTypedColumnValue<double>("BtcPDVSumm"):0.00}",
                ["PaymentInInstallmentsAmount1"] =
                    $"{contractEntity.GetTypedColumnValue<double>("BtcPayment1"):0.00}",
                ["PaymentInInstallmentsAmount2"] =
                    $"{contractEntity.GetTypedColumnValue<double>("BtcPayment2"):0.00}",
                ["PaymentInInstallmentsAmount3"] =
                    $"{contractEntity.GetTypedColumnValue<double>("BtcPayment3"):0.00}",
                ["DatePaymentInInstallments1"] = contractEntity.GetTypedColumnValue<DateTime>("BtcPaymentDate1"),
                ["DatePaymentInInstallments2"] = contractEntity.GetTypedColumnValue<DateTime>("BtcPaymentDate2"),
                ["DatePaymentInInstallments3"] = contractEntity.GetTypedColumnValue<DateTime>("BtcPaymentDate3"),
                ["Number"] = contractEntity.GetTypedColumnValue<string>("Number"),
                ["Date"] = contractEntity.GetTypedColumnValue<DateTime>("StartDate"),
                ["OrganizationFullName"] = organizationEntity?.GetTypedColumnValue<string>("BtcFullName") ?? string.Empty,
                ["OrganizationInPerson"] = organizationBillingInfo?.GetTypedColumnValue<string>("BtcVOsobi") ?? string.Empty,
                ["OrganizationActsOnBasis"] = organizationBillingInfo?.GetTypedColumnValue<string>("BtcDieNaPidstavi") ?? string.Empty,
                ["OrganizationTaxSystem"] = organizationBillingInfo?.GetTypedColumnValue<string>("BtcTaxSystem") ?? string.Empty,
                ["AccountFullName"] = payerName,
                ["AmountContract"] = $"{contractEntity.GetTypedColumnValue<double>("BtcSumm"):0.00}",
                ["AmountContractToStr"] = AmountContractToStr,
                ["ContractValidDate"] = contractEntity.GetTypedColumnValue<DateTime>("EndDate"),
                ["OrganizationAddress"] = organizationAddress,
                ["OrganizationEDRPOU"] = organizationEntity?.GetTypedColumnValue<string>("BtcEDRPOU1") ?? string.Empty,
                ["OrganizationIPN"] = organizationEntity?.GetTypedColumnValue<string>("BtcIPN") ?? string.Empty,
                ["OrganizationInvoiceNumber"] = organizationBillingInfo?.GetTypedColumnValue<string>("BtcAccountNumber") ?? string.Empty,
                ["OrganizationBank"] = organizationBillingInfo?.GetTypedColumnValue<string>("BtcBank") ?? string.Empty,
                ["OrganizationPhone"] = organizationEntity?.GetTypedColumnValue<string>("Phone") ?? string.Empty,
                ["OrganizationEmail"] = organizationCommunication?.GetTypedColumnValue<string>("Number") ?? string.Empty,
                ["OrganizationSignatoryPlant"] = organizationBillingInfo?.GetTypedColumnValue<string>("AccountManager_JobTitle") ?? string.Empty,
                ["OrganizationSignatory"] = organizationBillingInfo?.GetTypedColumnValue<string>("AccountManager_Name") ?? string.Empty,
                ["AccountName"] = payerName,
                ["MaxInterval"] = _maxInterval,
                ["Account_FullName"] = accountEntity?.GetTypedColumnValue<string>("BtcFullName") ?? string.Empty,
                ["Account_LegalAddress"] = FetchAccountLegalAddress(userConnection, accountEntity?.PrimaryColumnValue),
                ["Account_FaithfulEDRPOU"] = accountEntity?.GetTypedColumnValue<string>("BtcEDRPOU1") ?? string.Empty,
                ["Account_IPN"] = accountEntity?.GetTypedColumnValue<string>("BtcIPN") ?? string.Empty,
                ["Account_YouControl_CodePDV"] = accountEntity?.GetTypedColumnValue<string>("BtcCodePDV") ?? string.Empty,
                ["Account_YouControl_Address"] = accountEntity?.GetTypedColumnValue<string>("Address") ?? string.Empty,
                ["SupplierBillingInfo_Bank"] = supplierBillingInfo?.GetTypedColumnValue<string>("BtcBank") ?? string.Empty,
                ["SupplierBillingInfo_AccountNumber"] = supplierBillingInfo?.GetTypedColumnValue<string>("BtcAccountNumber") ?? string.Empty,
                ["Account_PrimaryEmail"] = FetchAccountCommunication(userConnection, accountEntity?.PrimaryColumnValue, _primaryEmailCommunicationTypeId),
                ["Account_PrimaryPhone"] = FetchAccountCommunication(userConnection, accountEntity?.PrimaryColumnValue, _primaryPhoneCommunicationTypeId),
                ["SupplierBillingInfo_Position"] = supplierBillingInfo?.GetTypedColumnValue<string>("EdlPosition") ?? string.Empty,
                ["SupplierBillingInfo_Signatory"] = supplierBillingInfo?.GetTypedColumnValue<string>("EdlSignatory") ?? string.Empty,
                ["SupplierBillingInfo_InPerson"] = supplierBillingInfo?.GetTypedColumnValue<string>("BtcVOsobi") ?? string.Empty,
                ["SupplierBillingInfo_ActsOnTheBasis"] = supplierBillingInfo?.GetTypedColumnValue<string>("BtcDieNaPidstavi") ?? string.Empty,
                ["Account_RegistrationDate"] = accountEntity?.GetTypedColumnValue<DateTime>("EdlRegistrationDate"),
                ["Account_RegistrationNumber"] = accountEntity?.GetTypedColumnValue<string>("EdlRegistrationNumber") ?? string.Empty,
                ["Organization_RegistrationDate"] = organizationRegistrationDate is null || organizationRegistrationDate == default(DateTime)
                    ? string.Empty
                    : organizationRegistrationDate.Value.ToString("dd.MM.yyyy"),
                ["Organization_RegistrationNumber"] = organizationEntity?.GetTypedColumnValue<string>("EdlRegistrationNumber") ?? string.Empty,
                ["CustomerBillingInfo_Position"] = customerBillingInfo?.GetTypedColumnValue<string>("EdlPosition") ?? string.Empty,
                ["CustomerBillingInfo_Signatory"] = customerBillingInfo?.GetTypedColumnValue<string>("EdlSignatory") ?? string.Empty,
                ["CustomerBillingInfo_InPerson"] = customerBillingInfo?.GetTypedColumnValue<string>("BtcVOsobi") ?? string.Empty,
                ["CustomerBillingInfo_ActsOnTheBasis"] = customerBillingInfo?.GetTypedColumnValue<string>("BtcDieNaPidstavi") ?? string.Empty,
                ["CustomerBillingInfo_InvoiceNumber"] = customerBillingInfo?.GetTypedColumnValue<string>("BtcAccountNumber") ?? string.Empty,
                ["CustomerBillingInfo_Bank"] = customerBillingInfo?.GetTypedColumnValue<string>("BtcBank") ?? string.Empty
            };

            opportunityCollection.Add(columns);
            
            return opportunityCollection;
        }

        private static IEnumerable<IReadOnlyDictionary<string, object>> GetOrderProductData(
            IEnumerable<Entity> orderProductEntities)
        {
            var opportunityProductCollection = new Collection<Dictionary<string, object>>();
            foreach (var entity in orderProductEntities)
            {
                opportunityProductCollection.Add(new Dictionary<string, object>
                {
                    ["BtcNumber"] = entity.GetTypedColumnValue<int>("BtcNumber"),
                    ["Product"] = entity.GetTypedColumnValue<string>("Product_Name"),
                    ["Period"] = $"{entity.GetTypedColumnValue<int>("BtcPeriod")}",
                    ["Interval"] = $"{entity.GetTypedColumnValue<int>("BtcInterval")}",
                    ["Unit"] = entity.GetTypedColumnValue<string>("Unit_ShortName"),
                    ["Quantity"] = entity.GetTypedColumnValue<double>("Quantity"),
                    ["Amount"] = $"{entity.GetTypedColumnValue<double>("Amount"):0.00}",
                    ["BtcVAT"] = entity.GetTypedColumnValue<string>("BtcVAT_Name"),
                    ["URL"] = entity.GetTypedColumnValue<string>("Product_BtcLeadProduct_URL"),
                    ["BtcDateStart"] = entity.GetTypedColumnValue<DateTime>("BtcDateStart"),
                    ["BtcDateFinish"] = entity.GetTypedColumnValue<DateTime>("BtcDateFinish")
                });

            }

            return opportunityProductCollection;
        }

        private static IEntitySchemaQueryFilterItem ExtractFilterFromParameters(
            UserConnection userConnection, Guid entitySchemaUId, IReadOnlyDictionary<string, object> parameters)
        {
			var managerItem = userConnection.EntitySchemaManager.GetItemByUId(entitySchemaUId);
            return parameters.ExtractEsqFilterFromReportParameters(userConnection, managerItem.Name) ?? throw new Exception();
        }

        private static string FetchAccountLegalAddress(
            UserConnection userConnection,
            Guid? accountId)
        {
            if (accountId is null || accountId == default(Guid))
            {
                return string.Empty;
            }

            var legalAddressEntity = BtcEntityHelperBase.GetLastEntity(
                "AccountAddress",
                new Dictionary<string, object>
                {
                    { "Account", accountId.Value },
                    { "AddressType", _legalAddressTypeId }
                },
                new List<string> { "Address" },
                userConnection,
                false,
                false);
            return legalAddressEntity?.GetTypedColumnValue<string>("Address") ?? string.Empty;
        }

        private static Entity FetchAccountBillingInfo(UserConnection userConnection, Dictionary<string, object> filters)
        {
            var accountBillingInfo =
                BtcEntityHelperBase.GetLastEntity(
                    "AccountBillingInfo",
                    filters,
                    new List<string> {
                        "Id", "BtcVOsobi", "BtcDieNaPidstavi", "BtcTaxSystem", "BtcAccountNumber", "BtcBank", "AccountManager.JobTitle",
                        "AccountManager.Name", "EdlPosition", "EdlSignatory", "BtcVOsobi", "BtcDieNaPidstavi"
                    },
                    userConnection,
                    false,
                    false);
            return accountBillingInfo;
        }

        private static string FetchAccountCommunication(
            UserConnection userConnection,
            Guid? accountId,
            Guid communicationTypeId)
        {
            if (accountId is null || accountId == default(Guid))
            {
                return string.Empty;
            }

            var communicationEntity = BtcEntityHelperBase.GetLastEntity(
                "AccountCommunication",
                new Dictionary<string, object>
                {
                    { "Account", accountId.Value },
                    { "CommunicationType", communicationTypeId }
                },
                new List<string> { "Number" },
                userConnection,
                false,
                false);
            return communicationEntity?.GetTypedColumnValue<string>("Number") ?? string.Empty;
        }
    }
}
