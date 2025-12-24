using System;
using System.Net;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using System.Globalization;

using Terrasoft.Common;
using Terrasoft.Core;
using Terrasoft.Core.Entities;
using Newtonsoft.Json;

using Btech.Base.Log;
using Btech.Base.Entities;
using static Terrasoft.Configuration.ML.MLTrainerService;


namespace Btech.YouControl
{
    public interface IYouscoreConnector
    {
        string CheckAccount();
    }
    public class BtcYouscoreHelperBuilder
    {
        private readonly string Type;
        public BtcYouscoreHelperBuilder(string type)
        {
            Type = type;
        }
        public IYouscoreConnector CreateConnector(Entity account, string edrpou, UserConnection UserConnection)
        {
            try
            {
                switch (Type)
                {
                    case "Paid":
                        return new BtcYouScoreHelperPaid(account, edrpou, UserConnection);
                    case "Express":
                        return new BtcYouScoreExpressAnalysisHelper(account, edrpou, Type, UserConnection);
                    case "Agressor":
                        return new BtcYouScoreExpressAnalysisHelper(account, edrpou, Type, UserConnection);
                    default:
                        return new BtcYouScoreHelper(account, edrpou, UserConnection);
                }
                
            }
            catch (Exception e)
            {
                throw new Exception("(401)");
            }
        }
    }
    public class BtcHelper
    {
        public virtual string CheckAccount() { return ""; }
        protected virtual string UpdateAccountByEDRPOU() { return ""; }

    }
    public class BtcYouScoreHelper: BtcHelper, IYouscoreConnector
    {
        protected CultureInfo Uk = CultureInfo.CreateSpecificCulture("uk-UA");
        protected CultureInfo En = CultureInfo.CreateSpecificCulture("en-US");
        protected Entity Account;
        protected string Edrpou;
        protected string ApiKey;
        protected string ConnectionURI;
        protected UserConnection UserConnection;
        protected LocalizableString SuccessMessage;
        public BtcYouScoreHelper(Entity account,string edrpou, UserConnection userConnection)
        {
            Edrpou = edrpou;
            Account = account;
            UserConnection = userConnection;
            ConnectionURI = "https://api.youscore.com.ua/v1/companyInfo/" + Edrpou;
            ApiKey = (string)Terrasoft.Core.Configuration.SysSettings.GetValue(UserConnection, "BtcApiKeyYouControl");
            SuccessMessage = new LocalizableString();
            SuccessMessage.SetCultureValue(Uk, "Дані контрагента успішно заповнені.");
            SuccessMessage.SetCultureValue(En, "The counterparty data has been successfully filled in.");
        }
        string IYouscoreConnector.CheckAccount()
        {
            return UpdateAccountByEDRPOU();
        }

        protected override string UpdateAccountByEDRPOU()
        {

            IAccountResponseObject responseObject = JsonConvert.DeserializeObject<FreeAccountResponseObject>(GetResponse());
            if (responseObject == null)
                throw new Exception("Incorrect EDRPOU");
            responseObject.UpdateAccount(ref Account, UserConnection);
            UpdateDirector(responseObject.GetDirector());
            UpdateAccountAddress(responseObject.GetAddress());
            return SuccessMessage;
        }

        protected void UpdateDirector(string director)
        {
			if(string.IsNullOrWhiteSpace(director)) return;

            var filters = new Dictionary<string, object>
            {
                {"Name", director},
                {"Account", Account.PrimaryColumnValue}
            };
            var contactEntity = BtcEntityHelperBase.GetEntities("Contact", filters, UserConnection).FirstOrDefault();
            bool createDirectorContact = (bool)Terrasoft.Core.Configuration.SysSettings.GetValue(UserConnection, "BtcCreateDirectorContactYouControl");
            if (contactEntity == null && createDirectorContact)
			{
				contactEntity = BtcEntityHelperBase.CreateEntity("Contact", UserConnection);
			}
			if(contactEntity != null)
			{
				contactEntity.SetColumnValue("Name", director);
				contactEntity.SetColumnValue("AccountId", Account.PrimaryColumnValue);
				contactEntity.SetColumnValue("JobId", new Guid("34f48df9-56e6-df11-971b-001d60e938c6"));//Должность директор
				contactEntity.SetColumnValue("JobTitle", "Директор");
				contactEntity.Save(false);
			}
        }

        protected void UpdateAccountAddress(string address)
        {
            var filters = new Dictionary<string, object>
            {
                {"Address", address},
                {"Account", Account.PrimaryColumnValue}
            };
            var accountAddressEntity = BtcEntityHelperBase.GetEntities("AccountAddress", filters, UserConnection).FirstOrDefault();
            if (accountAddressEntity == null)
                return;
            accountAddressEntity.SetColumnValue("AddressTypeId", new Guid("770bf68c-4b6e-df11-b988-001d60e938c6"));//Тип адреса: Юридический
            accountAddressEntity.Save(false);
        }

        public string GetResponse()
        {
            var request = WebRequest.Create(ConnectionURI) as HttpWebRequest;
            request.Method = "GET";
            request.Headers.Add("Authorization", "Bearer " + ApiKey);
            request.ContentType = "application/json";
            BtcLogHelperBase.AddRecordLog("request.RequestUri", $"{request.RequestUri}", UserConnection);

            using (var GetScoringResponse = (HttpWebResponse)request.GetResponse())
            {
                using (var reader = new StreamReader(GetScoringResponse.GetResponseStream()))
                {
                    string response = reader.ReadToEnd();
                    BtcLogHelperBase.AddRecordLog("response", response, UserConnection);
                    return response;
                }
            }
        }

    }
    
}
