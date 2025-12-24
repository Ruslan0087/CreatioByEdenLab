using System;
using System.Net;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using Terrasoft.Common;
using Terrasoft.Core;
using Terrasoft.Core.Entities;
using Terrasoft.Configuration;
using Newtonsoft.Json;
using Btech.Base.Entities;

namespace Btech.YouControl
{
    public class BtcYouScoreHelperPaid : BtcYouScoreHelper, IYouscoreConnector
    {
        protected LocalizableString VATSuccessMessage;
		protected LocalizableString NumberEmployeesSuccessMessage;
		protected LocalizableString NumberEmployeesErrorMessage;
        public BtcYouScoreHelperPaid(Entity account, string edrpou, UserConnection userConnection) : base(account, edrpou, userConnection){
            ConnectionURI = $"https://api.youscore.com.ua/v1/usr/{Edrpou}?showCurrentData={true}&apiKey={ApiKey}";
            VATSuccessMessage = new LocalizableString();
            VATSuccessMessage.SetCultureValue(Uk, "Дані про ПДВ успішно оновлені.");
            VATSuccessMessage.SetCultureValue(En, "VAT update.");
			NumberEmployeesSuccessMessage = new LocalizableString();
			NumberEmployeesSuccessMessage.SetCultureValue(Uk, "Дані про кількість співробітників успішно оновлені.");
			NumberEmployeesSuccessMessage.SetCultureValue(En, "The data on the number of employees has been successfully updated.");
			NumberEmployeesErrorMessage = new LocalizableString();
            NumberEmployeesErrorMessage.SetCultureValue(Uk, "Дані про кількість співробітників відсутні.");
            NumberEmployeesErrorMessage.SetCultureValue(En, "The data on the number of employees has empty.");
        }
        public override string CheckAccount()
        {
			bool isPaidPDV = (bool)Terrasoft.Core.Configuration.SysSettings.GetValue(UserConnection, "BtcIsPaidPDV");
			bool getInfoAboutNumberEmployees = (bool)Terrasoft.Core.Configuration.SysSettings.GetValue(UserConnection, "BtcGetInformationAboutNumberEmployees");
            if(isPaidPDV && !getInfoAboutNumberEmployees)
                return UpdateAccountByEDRPOU() + UpdateAccountPayerPDV();
			else if(!isPaidPDV && getInfoAboutNumberEmployees)
				return UpdateAccountByEDRPOU() + UpdateInformationAboutNumberEmployees();
			else if(isPaidPDV && getInfoAboutNumberEmployees)
				return UpdateAccountByEDRPOU() + UpdateAccountPayerPDV() + UpdateInformationAboutNumberEmployees();
            return UpdateAccountByEDRPOU();
        }
        private IAccountResponseObject GetAccountResponseObject()
        {
            string response = GetResponse();
            //IAccountResponseObject responseObject = JsonConvert.DeserializeObject<LegalNotAuthorityAccountResponseObject>(response);
            if (Edrpou.Length == 10)
            {
                //if (responseObject == null)
                //    throw new Exception("Incorrect EDRPOU");
				IAccountResponseObject responseFopObject = JsonConvert.DeserializeObject<FOPAccountResponseObject>(response);
                return responseFopObject;
            }
            //if(responseObject.GetContractorType().Equals("Відокремлений підрозділ (ВП)"))
            if(response.Contains("Відокремлений підрозділ (ВП)"))
			{
				IAccountResponseObject responseFOPObject = JsonConvert.DeserializeObject<FOPAccountResponseObject>(response);
				return responseFOPObject;
			}
			//if(responseObject.GetContractorType().Equals("Юридична особа (ЮО)"))
			if(response.Contains("Юридична особа (ЮО)"))
			{
				IAccountResponseObject responseLegalNotAuthorityObject = JsonConvert.DeserializeObject<LegalNotAuthorityAccountResponseObject>(response);
				return responseLegalNotAuthorityObject;
			}
			else
			{
				IAccountResponseObject responseLegalAccountObject = JsonConvert.DeserializeObject<LegalAccountResponseObject>(response);
				return responseLegalAccountObject;
			}
            //if (responseObject == null)
            //    throw new Exception("Incorrect EDRPOU");
				
			IAccountResponseObject responseObject = JsonConvert.DeserializeObject<LegalNotAuthorityAccountResponseObject>(response);
            return responseObject;
        }
		
        protected override string UpdateAccountByEDRPOU()
        {
            IAccountResponseObject accountResponse = GetAccountResponseObject();
            accountResponse.UpdateAccount(ref Account, UserConnection);
            UpdateDirector(accountResponse.GetDirector());
            UpdateAccountAddress(accountResponse.GetAddress());
            return SuccessMessage;
        }
		
		protected string UpdateInformationAboutNumberEmployees()
        {
            ConnectionURI = $"https://api.youscore.com.ua/v1/staff/{Edrpou}?showCurrentData=true&showPrompt=false&apiKey={ApiKey}";
            string response = "";
			try{
				response = GetResponse();
			}
			catch (WebException ex)
			{
				if (ex.Response == null)
				{
					return NumberEmployeesErrorMessage;
				}
				using (var streamReader = new StreamReader(ex.Response.GetResponseStream()))
				{
					Btech.Base.Log.BtcLogHelperBase.AddRecordLog("UpdateInformationAboutNumberEmployees.streamReader", streamReader.ReadToEnd().ToString(), UserConnection); // логирование
				}
				return NumberEmployeesErrorMessage;
			}
            List<NumberEmployeesResponse> responseObject = JsonConvert.DeserializeObject<List<NumberEmployeesResponse>>(response);
            if (responseObject == null)
			{
				return NumberEmployeesErrorMessage;
			}
                
			if(responseObject.Count() > 0)
			{
				foreach(var item in responseObject)
				{
					var detailEntity = BtcEntityHelperBase.GetOrCreateEntity("BtcAccountNumberEmployees",
						new Dictionary<string, object>
						{
							{"BtcAccount", Account.PrimaryColumnValue},
							{"BtcYear", item.year}
						}, UserConnection);
					if(detailEntity != null)
					{
						detailEntity.SetColumnValue("BtcMinNumber", item.min);
						detailEntity.SetColumnValue("BtcMaxNumber", item.max);
						detailEntity.SetColumnValue("BtcAccountId", Account.PrimaryColumnValue);
						detailEntity.SetColumnValue("BtcYear", item.year);
						detailEntity.Save(false);
					}
				}
			}
            return NumberEmployeesSuccessMessage;
        }
		
        protected string UpdateAccountPayerPDV()
        {
            ConnectionURI = $"https://api.youscore.com.ua/v1/vat/{Edrpou}?showCurrentData={true}&apiKey={ApiKey}";
			string response = "";
			try{
				response = GetResponse();
			}
            catch{
				Btech.Base.Log.BtcLogHelperBase.AddRecordLog("BtcYouScoreHelperPaid.UpdateAccountPayerPDV.error", "string response = GetResponse();", UserConnection); // логирование
				return "";
			}
            PayerPDV responseObject = JsonConvert.DeserializeObject<PayerPDV>(response);
            if (responseObject == null)
                return "";
            Account.SetColumnValue("BtcUpdateInformationDate", DateTime.Now);
            Account.SetColumnValue("BtcCodePDV", responseObject.code);
            Account.Save(false);
            return VATSuccessMessage;
        }

    }
	
	public class NumberEmployeesResponse
    {
        public int year { get; set; }
        public int max { get; set; }
        public int min { get; set; }
    }
	
    public class PayerPDV
    {
        public string code { get; set; }
    }
}