namespace Expertus.Creatio.Data;

public static class DbConst
{
    public static class Communication
    {
        public static readonly Guid Phone = new("e037f25a-d7bc-df11-b00f-001d60e938c6");

        public static class Types
        {
            public static readonly Guid PrimaryEmail = new("3f2d0f43-eab9-4025-8a87-6936abe598fd");
            public static readonly Guid AdditionalEmail = new("d14eea4f-1559-4b2c-a133-a697ddfe67ee");
            public static readonly Guid MobilePhone = new("d4a2dc80-30ca-df11-9b2a-001d60e938c6");
            public static readonly Guid ExtensionPhone = new("e9d91e45-8d92-4e38-95a0-ef8aa28c9e7a");
            public static readonly Guid Phone = new("6a3fb10c-67cc-df11-9b2a-001d60e938c6");
            public static readonly Guid BusinessPhone = new("3dddb3cc-53ee-49c4-a71f-e9e257f59e49");
            public static readonly Guid AlternatePhone = new("2b387201-67cc-df11-9b2a-001d60e938c6");
            public static readonly Guid OtherPhone = new("21c0d693-9a52-43fa-b7f1-c6d8b53975d4");
            public static readonly Guid HomePhone = new("0da6a26b-d7bc-df11-b00f-001d60e938c6");
            public static readonly Guid InternetOrder = new("d7347963-628c-4644-a53a-7cc6ee2271ac");
            public static readonly Guid Web = new("6a8ba927-67cc-df11-9b2a-001d60e938c6");
        }
    }

    public static class Products
    {
        public static class Categories
        {
            public static readonly Guid MainProduct = new("4ba4d512-a420-4e8e-9bf6-cc876cb4eaab");
            public static readonly Guid Nomenclature = new("ad0fecfd-3b90-45c4-a9ac-4af5e6bbd3f2");
        }

        public static class NomenclatureTypes
        {
            public static readonly Guid Prepayment = new("aa8fe939-d496-4a79-8847-2567736c2b8f");
            public static readonly Guid Main = new("684c4936-f851-4cdd-a631-7ca49f9cfad8");
            public static readonly Guid Alternative = new("767d594b-a8c6-44db-ba6b-87f8c7ffdeb2");
            public static readonly Guid AlternativeService = new("cd71adcc-8b96-4a73-9aab-f86130854213");
            public static readonly Guid SeminarServices = new("ad4e17b2-b70b-4ad6-9ef9-0c710b40da5c");
            public static readonly Guid SchoolServices = new("bc0725ec-a23b-45a1-ad6c-3a4ba7eedc53");
            public static readonly Guid Present = new("2ab8536b-775f-4729-9757-233bc77a5fe3");
        }

        public static class Formats
        {
            public static readonly Guid PrintedVersion = new("a3e2325b-d73b-44fb-ada1-20f9da56b6c4");
            public static readonly Guid ElectronicVersion = new("8fe06d79-51cb-43ea-a13a-1b352fbaa947");
            public static readonly Guid ReferenceSystem = new("fb40f740-21db-4f20-ad0d-f5930aedb21a");
            public static readonly Guid OnlineSeminarRecording = new("9ec738f0-a25d-46f5-8abb-ffaeff8eb6bf");
            public static readonly Guid OnlineSeminar = new("83433016-5721-45a5-97a1-fc40356438ba");
            public static readonly Guid OfflineSeminar = new("5f397cfa-8f1f-4b75-8a87-99e5c63ce904");
            public static readonly Guid OfflineSeminarUkraine = new("9a9305eb-c113-47c9-9b45-5f5a94d3fb65");
            public static readonly Guid OfflineSeminarKyiv = new("fbdb321f-59c9-45a8-9420-fee78fb832e8");
            public static readonly Guid OnlineSchool = new("f30dd985-16ca-4521-b402-de4acf611a34");
        }

        public static class MainProductTypes
        {
            public static readonly Guid Schools = new("5e33103c-8abb-476e-9a00-f54db5597ab1");
            public static readonly Guid Periodicals = new("631a9c25-d83b-4456-844b-fb508aba7e4a");
            public static readonly Guid Seminars = new("99992a76-e28b-49af-b796-1aa068842ed6");
            public static readonly Guid HelpSystems = new("dfe7897c-8cf3-4544-9a8b-112070d572af");
        }
    }

    public static class Units
    {
        public static readonly Guid Hours = new("cf8f1057-62e6-df11-971b-001d60e938c6");
        public static readonly Guid Kilograms = new("b3c135bc-21be-4247-96c3-ac2bccb1bc04");
        public static readonly Guid Months = new("b81f9062-62e6-df11-971b-001d60e938c6");
    }

    public static class EmailCampaigns
    {
        public static class Statuses
        {
            public static readonly Guid Sent = new("75f7e371-60c0-4fdf-8814-8d37402a1501");
            public static readonly Guid Failed = new("6dfd0aff-bedd-4ca4-b2a7-48f75a9bc57d");
            public static readonly Guid Scheduled = new("43f34fc6-2c61-4b5a-9770-fb3d5b878748");
            public static readonly Guid Draft = new("59042b49-bdb8-4e36-8d7c-7ac9875b9d7a");
            public static readonly Guid Canceled = new("a485d1a0-03a9-41cc-a805-f10d858662f0");
        }
    }

    public static class Contacts
    {
        public static class Types
        {
            public static readonly Guid Customer = new("00783ef6-f36b-1410-a883-16d83cab0980");
            public static readonly Guid Employee = new("60733efc-f36b-1410-a883-16d83cab0980");
        }
    }

    public static class SubscriptionStatusSources
    {
        public static readonly Guid Id3 = new("b412c0ab-c6bc-4680-8a37-3f73de8c9d34");
        public static readonly Guid Esputnik = new("3090eeb0-3d69-4a99-9f36-d69abe7c34d3");
        public static readonly Guid BusinessProcess = new("06b8c45e-4d37-4a16-97ed-1c80355f5709");
    }

    public static class Leads
    {
        public static class QualifyStatuses
        {
            public static readonly Guid Disqualified = new("128c3718-771a-4d1e-9035-6fa135ca5f70");
            public static readonly Guid New = new("ceb70b3c-985f-4867-ae7c-88f9dd710688");
            public static readonly Guid Qualification = new("d790a45d-03ff-4ddb-9dea-8087722c582c");
            public static readonly Guid QualificationNotPassed = new("802f8fa9-259f-42a3-b886-82119d9ffabb");
        }

        public static class Statuses
        {
            public static readonly Guid New = new("bd3511f8-f36b-1410-4493-1c6f65e16a07");
        }

        public static class Types
        {
            public static readonly Guid SubscriptionRenewal = new("79077f7f-dca2-4862-a869-171d66ba7751");
            public static readonly Guid Receivables = new("3f9dca07-fcb9-41be-9e2d-ab365e4d1e68");
            public static readonly Guid NewSales = new("4eb933c2-d7bb-4711-8d57-3e59c2bcdc0f");
            public static readonly Guid IncomingSales = new("4bf74582-b20f-4e84-b929-ca4d5cf2b7b7");

            public static class Statuses
            {
                public static readonly Guid Discovered = new("5b3d1046-fc16-45c8-a5a1-298dfc857546");
            }

            public static class Details
            {
                public static readonly Guid PQL = new("5a9a1f1a-a07a-432c-a159-b8b96f0aa127");
            }
        }

        public static class DisqualifyReasons
        {
            public static readonly Guid NoCampaignConnection = new("38cb0282-36bc-4218-94fe-2404871a1c79");
            public static readonly Guid NoMatchMainProduct = new("99b6ee7c-0b30-415f-b243-cf95219511ab");
            public static readonly Guid InvalidEvent = new("455702c1-5ebe-489c-9322-3b0c1e87fd11");
            public static readonly Guid PositionCoefficientLessThanZero = new("5c40db0f-3ed5-4d82-9a1b-65e9def245b0");
            public static readonly Guid HelpSystemsHaveGreaterPriority = new("89062b16-33f2-47c7-b4eb-635b616eceab");
            public static readonly Guid HelpSystemsNotPassedByPriority = new("3617fa85-7f59-4702-a0ad-f14d5697e2c2");
            public static readonly Guid PeriodicalsNotPassedByPriority = new("23fa2787-d287-46bc-86d9-2a3eb37001a0");
            public static readonly Guid SeminarsNotPassedByPriority = new("a4ae05f6-60fa-443e-bf01-146e18ab9eb8");
            public static readonly Guid SchoolsNotPassedByPriority = new("01f717a1-51c5-497b-8d00-e19689517736");
            public static readonly Guid EmployeeContact = new("77f9390a-264d-4b82-872a-d30948f7ff57");
            public static readonly Guid MissingPhone = new("51ec8a12-432a-44a1-9b2d-4ec5160ceecc");
            public static readonly Guid MissingMainProduct = new("48b55355-15a1-4567-868a-10d3f29188e9");
            public static readonly Guid MainProductNotExists = new("bc309cd3-bd8d-4243-81db-f0e12555c1e2");
            public static readonly Guid ContactNotExists = new("c2b14562-7f9c-4fa7-be82-dd7daefa068f");
            public static readonly Guid SeminarsProductVersionNotExists = new("2d875368-57c5-436b-a026-35c7ac472f9d");
            public static readonly Guid SeminarsDateLessThanEventDate = new("b57c1208-6cb8-4f99-866c-a79510f3aa3b");
            public static readonly Guid ActiveSubscription = new("72943a35-6b0c-4c95-902c-f6602508fea7");
            public static readonly Guid CurrentYearSubscription = new("df6d98f2-46cd-4789-bb4c-cb50db13381a");
        }

        public static class RegisteredMethod
        {
            public static readonly Guid AddedManually = new("240ab9c6-4d7c-4688-b380-af44dd147d7a");
        }

        public static class InformationSources
        {
            public static readonly Guid IncomingCall = new("7eb930b0-f36b-1410-4893-1c6f65e16a07");
        }
    }

    public static class Activities
    {
        public static class Calls
        {
            public static class Results
            {
                public static readonly Guid LeadDisqualification = new("f094e08c-55bd-4184-8dbb-30e7d3954d9a");

                public static class Types
                {
                    public static readonly Guid ClosedBySystem = new("96512bf1-81ed-4b61-a545-7d28f141ba2a");
                    public static readonly Guid Missed = new("7d6fcad9-4e6c-4af8-a7f3-b04ea1a444c0");
                }
            }
        }

        public static class Categories
        {
            public static readonly Guid Call = new("e52bd583-7825-e011-8165-00155d043204");
            public static readonly Guid CallTask = new("03df85bf-6b19-4dea-8463-d5d49b80bb28");
        }

        public static class Kinds
        {
            public static readonly Guid New = new("d0105919-2301-4838-affa-666b21c69714");
            public static readonly Guid Recall = new("69fb6777-dd28-479a-a344-403683955bad");
        }

        public static class Status
        {
            public static readonly Guid Completed = new("4bdbb88f-58e6-df11-971b-001d60e938c6");
            public static readonly Guid Canceled = new("201cfba8-58e6-df11-971b-001d60e938c6");
        }

        public static class Result
        {
            public static class Type
            {
                public static readonly Guid PostPaidContractVerification = new("266d5d56-6ca4-40bb-9947-aca6e12215a9");
                public static readonly Guid InstallmentPaymentContractVerification = new("9433ac2d-1d35-46e8-b1ed-5f98d42fa3f4");
            }
        }
    }

    public static class Accounts
    {
        public static readonly Guid ExpertusTEK = new("e308b781-3c5b-4ecb-89ef-5c1ed4da488e");
        public static readonly Guid ExpertPlatforms = new("17a54101-91e6-430c-b2b4-114b86709d60");

        public static class EnterpriseTypes
        {
            public static readonly Guid Budget = new("7d7cb427-3437-47f6-bfff-33a7beedf3ee");
        }

        public static class Types
        {
            public static readonly Guid OurCompany = new("57412fad-53e6-df11-971b-001d60e938c6");
        }

        public static class PersonTypes
        {
            public static readonly Guid IndividualEntrepreneur = new("5e1a7668-9ef6-48fc-873c-dcb64fb69d14");
        }
    }

    public static class Campaigns
    {
        public static class Stages
        {
            public static readonly Guid Active = new("27f566b7-f79e-43dc-81c1-b790985ad5cb");
        }
    }

    public static class Payments
    {
        public static class Methods
        {
            public static readonly Guid Postpay = new("471e65d3-b9fe-4b5d-8d33-dd46a770f21f");
            public static readonly Guid Advance = new("7b4cea82-ff18-4a16-9ac2-c2649748f55f");
            public static readonly Guid InstallmentPayment = new("2a23de6e-8b64-44d6-9498-49e093603136");
        }

        public static class Statuses
        {
            public static readonly Guid PaymentWaiting = new("448d1338-d3a5-4fd4-9a6e-769403f89896");
            public static readonly Guid Planned = new("bfe38d3d-bd57-48d7-a2d7-82435cd274ca");
            public static readonly Guid Unpaid = new("448d1338-d3a5-4fd4-9a6e-769403f89896");
            public static readonly Guid PartiallyPaid = new("a2f17c7b-956b-47c8-9ea5-b545b74a26f6");
            public static readonly Guid Paid = new("4721338e-a5f1-4529-96be-d3f311518812");
            public static readonly Guid Overpayment = new("84022903-ba2d-4d74-bb03-d33e9bc9a456");
        }
    }

    public static class Contracts
    {
        public static class Types
        {
            public static readonly Guid PrintedPeriodical = new("102ad6be-51f6-4cd9-91ea-39e63058580d");
            public static readonly Guid ServiceContract = new("42362d02-3b97-4fae-8da3-853b871f4569");
            public static readonly Guid ElectronicProduct = new("8ce2c1c3-93f5-42c7-a2c8-eb2a1b0cf07a");
            public static readonly Guid SchoolContract = new("a501d33a-1381-46ec-b42f-98d2023b51aa");
            public static readonly Guid Workshops = new("bd79e5ca-bb6c-4a40-bf9c-a6139a86f159");
        }

        public static class States
        {
            public static readonly Guid Canceled = new("bb08517b-c579-4831-975a-e9e870ccdceb");
            public static readonly Guid Draft = new("8f7197fb-af9c-4674-9c7d-3d7d32aa3d2e");
        }
    }

    public static class Lots
    {
        public static class Types
        {
            public static readonly Guid PromotionalPrice = new("3acf670e-99bc-465a-bd18-0e5472160ebe");
            public static readonly Guid BasePrice = new("656a1c6b-1bb4-48c0-b3ae-487f18a9e74f");
            public static readonly Guid IndividualDiscount = new("a7f84126-1bf5-4953-ab1c-4f6533ba092a");
        }

        public static class ActionTypes
        {
            public static readonly Guid MonthsForFree = new("329ed265-23bf-41b0-8970-c4846b9c6b39");
            public static readonly Guid DiscountPlusGift = new("6099c836-618e-405d-bb06-a94743373805");
            public static readonly Guid Gift = new("c10e714f-764c-42fb-bd9c-8806ee9571ed");
        }
    }

    public static class Prescripts
    {
        public static class Stages
        {
            public static readonly Guid Approved = new("095b5063-1ffd-4118-a860-a2c35739fb79");
        }
    }

    public static class Receipts
    {
        public static class Types
        {
            public static readonly Guid Main = new("240d27d2-e4fb-43ca-8418-3c729b2c1503");
            public static readonly Guid Child = new("ccfd3fe2-a7e7-429d-b16e-fd6cc5ceaed1");
        }
    }

    public static class Licenses
    {
        public static class Types
        {
            public static readonly Guid Classic = new("b8794283-ea41-4386-aa78-aff0f94c7ffa");
            public static readonly Guid Gift = new("fb1b26ed-776d-4e4c-aba3-95ef4ed60927");
        }

        public static class Stages
        {
            public static readonly Guid Activated = new("42297a46-4e71-465f-8124-804f1a8d583d");
        }
    }

    public static class Orders
    {
        public static class GlStatuses
        {
            public static readonly Guid Approved = new("ade78c7b-5353-4b90-a004-6b7a7b9a0ea9");
            public static readonly Guid BadDebt = new("24ea57f5-2ca3-486a-bedd-86c922f8189b");
            public static readonly Guid ConfirmedGl = new("ade78c7b-5353-4b90-a004-6b7a7b9a0ea9");
        }

        public static class Stages
        {
            public static readonly Guid ClosedSuccessfully = new("5b9bad44-d76c-4f49-9902-76b649cc705c");
            public static readonly Guid InvoiceSent = new("8445ce95-cbe1-4591-a1d8-6c705b7304ea");
            public static readonly Guid InProgress = new("8445ce95-cbe1-4591-a1d8-6c705b7304ea");
        }

        public static class Sources
        {
            public static readonly Guid Campaign = new("cd3d3f96-f531-451d-80b0-147a1216b00e");
            public static readonly Guid OnlineShop = new("c57b8a8a-0253-4f5a-b161-3b252706e332");
        }

        public static class PaymentMethods
        {
            public static readonly Guid Postpay = new("471e65d3-b9fe-4b5d-8d33-dd46a770f21f");
        }
    }

    public static class Addresses
    {
        public static class Types
        {
            public static readonly Guid ForPublications = new("8841447e-d81b-4a98-b645-7a4890375cdb");
            public static readonly Guid Legal = new("770bf68c-4b6e-df11-b988-001d60e938c6");
        }
    }

    public static class SysCultures
    {
        public static readonly Guid US = new("a5420246-0a8e-e111-84a3-00155d054c03");
        public static readonly Guid UA = new("f0ea9715-8757-474c-aee9-743d672e48c9");
    }

    public static class SysAdminUnit
    {
        public static readonly Guid ActivityReadEditRights = new("337fe91d-0e1e-4492-a3bb-8f5232b8835c");
        public static readonly Guid ActivityReadRights = new("d0afe823-3a0e-447f-9d1e-e43025079f6e");
        public static readonly Guid SystemAdministrators = new("83a43ebc-f36b-1410-298d-001e8c82bcad");
        public static readonly Guid Supervisor = new("7f3b869f-34f3-4f20-ab4d-7480a5fdf647");
        public static readonly Guid Analyst = new("74740805-8a28-454c-a9a1-18229289581f");
        public static readonly Guid BillingManager = new("186ec548-3736-407a-b72b-9e7ff28612a7");
    }

    public static class Notification
    {
        public static class Type
        {
            public static readonly Guid Notification = new("685e7149-c015-4a4d-b4a6-2e5625a6314c");
        }
    }

    public static class SysModuleReports
    {
        public static readonly Guid ServiceContractFop = new("351e8b98-5a00-46d8-372b-80133884c3aa");
        public static readonly Guid InvoiceFop = new("6468237a-8a34-9b79-15cb-8a2650f02085");
        public static readonly Guid InvoiceLlc = new("d43addbd-1172-f9ae-d214-9c32876049ca");
        public static readonly Guid AcceptanceActFop = new("43ad7888-ad5c-8494-bcbd-89fe67767e3e");
        public static readonly Guid PeriodicalsPurchaseContract = new("ae5e291c-c2ea-0a86-7945-e466b5a9d8a5");
        public static readonly Guid SeminarsOfflineContract = new("cbb4fabc-1bc5-71e4-abbb-b6705e877161");
        public static readonly Guid SeminarsOnlineContract = new("43bbfd30-3cf8-3cff-4b6e-7750ecaff8e6");
        public static readonly Guid SeminarsOfflineUkraineContract = new("b13d3036-0116-ef9e-3951-b9d778fd1462");
        public static readonly Guid Waybill = new("12b6236c-aa8f-ad6e-38f7-6e258b1cd3d8");
        public static readonly Guid SchoolSeminarContract = new("cdf2eeb5-1df3-5248-ebec-bf8415b4aa55");
        public static readonly Guid DbLicenseAgreementExpertPlatforms = new("bbde10b1-4ff2-1a77-b97b-2fac15ddaaba");
        public static readonly Guid Calculation = new("862ca127-bb7d-0af6-148f-6c349a3c0273");
        public static readonly Guid GuaranteeCard = new("8ff0ac92-e321-4913-84a5-9637528c1b71");
        public static readonly Guid GuaranteeCardFop = new("b64ae465-12fd-4a71-a823-822043f16911");
    }

    public static class PrintFormSettings
    {
        public static class ServiceContractFop
        {
            public static readonly Guid StartDateVisible = new("83943590-c902-4e94-929f-7c3b37861a3e");
            public static readonly Guid EndDateVisible = new("a841d5cc-67e5-4847-a004-05b14be090bb");
            public static readonly Guid PaymentFromActSigningDate = new("4189a2e3-fc37-4f37-9c67-0b893bcccdf5");
            public static readonly Guid StateClassifier = new("827c7097-5c56-4482-bc48-794bb080d8c8");
            public static readonly Guid AccountTaxForm = new("3ee9e1c3-02aa-431e-a3e8-5d8c82b1fe05");
            public static readonly Guid IntervalVisible = new("65aa38df-b54a-4f8e-9271-cfafc5817bd0");
            public static readonly Guid PeriodVisible = new("0f73760b-e4e8-4393-b4f8-74d87e1143d8");
            public static readonly Guid UsePiecesUnit = new("70eca71d-0f88-444c-9b5b-71518f78c320");
            public static readonly Guid StampVisible = new("db46d9ae-4fa3-4957-b28a-556a59294e26");
            public static readonly Guid SignatureVisible = new("96a79e20-cd2b-4c56-bbc8-0a8a8c38dda8");
        }

        public static class InvoiceFop
        {
            public static readonly Guid UsePiecesUnit = new("141ec5a0-daaf-40e6-a996-638ca7f88dd5");
            public static readonly Guid StampVisible = new("7036062f-f023-4f3c-ada0-9d74faf69f3b");
            public static readonly Guid SignatureVisible = new("ddbcee3d-f387-4fac-ad7f-1f0adc625db4");
        }

        public static class InvoiceLlc
        {
            public static readonly Guid IntervalVisible = new("84af0543-718c-4e9e-958b-2cd29fcfe534");
            public static readonly Guid StampVisible = new("a98b4a96-66d2-43e3-a93c-38041a8ef8a6");
            public static readonly Guid SignatureVisible = new("88b89c11-813d-47e2-980c-fbf95fe4bf27");
        }

        public static class AcceptanceActFop
        {
            public static readonly Guid StampVisible = new("9cb11f29-250f-4cfc-b6da-2bdd23932801");
            public static readonly Guid SignatureVisible = new("67a872a4-3e09-40a6-bd7a-2204178ebcb3");
            public static readonly Guid StartDateVisible = new("4a196826-1710-4bec-8bb7-77532e399936");
            public static readonly Guid PeriodVisible = new("9748c528-cc54-4a81-8a1e-9f179c0f3600");
            public static readonly Guid IntervalVisible = new("e3687102-5997-436d-ae1b-6e350c3ab6a3");
            public static readonly Guid UsePiecesUnit = new("2fb83968-c214-4f8b-b6af-725ce9dfa612");
        }

        public static class PeriodicalsPurchaseContract
        {
            public static readonly Guid StampVisible = new("83622da9-ad61-467c-9fe3-ee8458287b11");
            public static readonly Guid SignatureVisible = new("d274119f-3116-4e63-abea-867d9bc15feb");
            public static readonly Guid ContractEndDateVisible = new("a2216812-d753-47b2-93e3-42bfe9bf41c1");
            public static readonly Guid TablePartPeriodVisible = new("c802dcf1-5f29-4480-a6c8-ccde7c169ec5");
            public static readonly Guid TablePartIntervalVisible = new("b5fe7896-999a-4009-9d4b-65869b6ea2cd");
            public static readonly Guid MagazinesVisible = new("0965fcfc-bd23-4c2e-b271-d51ea23bf8d2");
            public static readonly Guid PeriodicalsVisible = new("25d1bf78-fb9a-4ea9-96c0-1e6487a3e4a2");
            public static readonly Guid NewspapersVisible = new("e1eef4c4-4b4f-4ff4-9dab-642be79b8560");
            public static readonly Guid PressVisible = new("e2eb8e28-5a4f-4f7f-a10a-6d699bce98a0");
            public static readonly Guid ContractStartDateVisible = new("8fdacad2-556f-4401-81cb-b61450e23490");
        }

        public static class SeminarsOfflineContract
        {
            public static readonly Guid ContractStartDate = new("b48752b8-76c8-44bb-9633-bbb953546143");
            public static readonly Guid ContractEndDateVisible = new("98ac6e8e-590d-4a47-a9ed-51fe8e77a54f");
            public static readonly Guid StampVisible = new("96c19d8f-e214-4d6d-9855-e16cb056eb91");
            public static readonly Guid SignatureVisible = new("a94a9048-7bc1-4fd5-8650-5df6d0af58a2");
            public static readonly Guid StateClassifier = new("fd0bc7ec-8709-4ccb-92a7-7fc074e63606");
        }

        public static class SeminarsOnlineContract
        {
            public static readonly Guid ContractStartDate = new("9ee13f0e-8af6-43ce-80e6-13450a935fd4");
            public static readonly Guid ContractEndDateVisible = new("f9a5b8e2-a7bf-4cc5-b6d7-cf7a47ee7993");
            public static readonly Guid StampVisible = new("285c0886-7d27-4956-a91b-827be93b6bdd");
            public static readonly Guid SignatureVisible = new("416ed329-dd07-408d-ad06-71b6a435949a");
            public static readonly Guid StateClassifier = new("6a4205b9-45d7-4d7a-bee5-0458b2b229dd");
        }

        public static class SeminarsOfflineUkraineContract
        {
            public static readonly Guid ContractStartDate = new("9f3dc537-3857-4cc6-9ae7-ed75e9b72b99");
            public static readonly Guid ContractEndDateVisible = new("55692e60-854a-4dd0-ad2b-deadbbd85663");
            public static readonly Guid StampVisible = new("f7c266f3-2460-4c15-891e-3202bc72f4c7");
            public static readonly Guid SignatureVisible = new("0e16ec80-c18f-49b1-bfc3-ef29a14e257e");
            public static readonly Guid StateClassifier = new("d8e28c17-1308-475b-a218-e8623b768659");
        }

        public static class SchoolSeminarContract
        {
            public static readonly Guid ContractStartDate = new("f47bdfc0-dad3-4f7f-9ff6-9a328e3c764c");
            public static readonly Guid ContractEndDateVisible = new("90b43ac1-0223-4935-b598-1b00eb6cd534");
            public static readonly Guid StampVisible = new("f3509855-7a2f-4f6a-ab92-7922a0e944ad");
            public static readonly Guid SignatureVisible = new("84b43e30-124e-453f-8618-a5cf392c9fb6");
            public static readonly Guid StateClassifier = new("6b184a3c-7206-49ad-921c-c0b9b59e1705");
            public static readonly Guid PaymentBasedOnServiceActVisible = new("041cadd1-c378-452a-b98b-950379d9660b");
            public static readonly Guid PaymentWithinThirtyDaysVisible = new("41a3a8d1-59cf-47e4-907a-41e368c365a8");
        }

        public static class DbLicenseAgreementExpertPlatforms
        {
            public static readonly Guid ContractStartDate = new("58197f71-4401-4108-bac4-5269bf926f3c");
            public static readonly Guid ContractEndDateVisible = new("4a9b1634-0e45-4b82-84bb-7978a7bc2f50");
            public static readonly Guid StampVisible = new("efb7ea47-087d-4e32-8615-b72fc461d82d");
            public static readonly Guid SignatureVisible = new("7800ac45-6f10-450f-8a9c-7eb997107e5f");
            public static readonly Guid StateClassifier = new("85e936c7-8d44-46d6-acb0-43a79f096bbf");
            public static readonly Guid IntervalVisible = new("ade1618c-ef4d-4b6c-a784-3e1530e7c736");
        }

        public static class Calculation
        {
            public static readonly Guid StampVisible = new("d254a03c-d369-4959-a71a-0813c43ece82");
            public static readonly Guid SignatureVisible = new("871cc2f2-9881-4d11-9184-5f7ba11be80e");
            public static readonly Guid ContractStartDate = new("c82f93f6-bacf-4b24-ab47-018b32d03010");
        }

        public static class Waybill
        {
            public static readonly Guid StampVisible = new("9e9a2134-668a-4707-8c91-b9e3bd58c499");
            public static readonly Guid SignatureVisible = new("75c2c2f4-e1b5-4e97-a3f5-367139e76d14");
            public static readonly Guid IntervalVisible = new("02e87892-fdba-46f4-bbf4-bf4ef49955d8");
            public static readonly Guid PeriodVisible = new("2f5953f0-45ae-4daa-be25-81ba85ab1227");
        }
    }

    public static class Files
    {
        public static class Types
        {
            public static readonly Guid Link = new("539bc2f8-0ee0-df11-971b-001d60e938c6");
        }

        public static class Extensions
        {
            public static readonly Guid Pdf = new("1f745387-35d3-43d0-a7d0-fe32bb953228");
        }
    }

    public static class Calls
    {
        public static class Directions
        {
            public static readonly Guid Incoming = new("1d96a65f-2131-4916-8825-2d142b1000b2");
        }
    }

    public static class VATs
    {
        public static readonly Guid WithoutVAT = new("d8bcfade-4fe3-4084-8644-cec6792e7747");
        public static readonly Guid NoVAT = new("2d8e2b83-edf2-4f4b-b130-4851a42b483a");
    }

    public static class Documents
    {
        public static class Types
        {
            public static readonly Guid GuaranteeCard = new("e229da6d-2ecf-4dbe-bfc9-437397baf32e");
        }
    }
}
