using System;
using System.Net;
using System.Text;
using System.Linq;
using System.Data;
using System.IO;
using System.Web;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.ServiceModel.Activation;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Globalization;
using Btech.Base.Log;
using Btech.Base.Entities;
using Terrasoft;
using Terrasoft.Common;
using Terrasoft.Core;
using Terrasoft.Core.Configuration;
using Terrasoft.Core.DB;
using Terrasoft.Core.Entities;
using Terrasoft.Core.Process;
using Terrasoft.Core.Process.Configuration;
using Terrasoft.Core.Store;
using Terrasoft.Configuration;
using Terrasoft.Configuration.ReportService;

using System.Runtime.Serialization;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

using System.Xml;
using System.Xml.Linq;


namespace Btech.YouControl
{
    public class BtcYouScoreExpressAnalysisHelper: BtcYouScoreHelper, IYouscoreConnector
    {
        protected LocalizableString ExpressSuccessMessage;
        protected LocalizableString ExpressErrorMessage;
        private readonly bool IsAgressor = false;
        protected string ExpressApiKey;
        public static string connectionURI = "https://api.youscore.com.ua/v1/expressAnalysis/";
        public static string connectionAggressorsURI = "https://api.youscore.com.ua/v1/expressAnalysis/aggressors/";

        public BtcYouScoreExpressAnalysisHelper(Entity account, string edrpou, string type, UserConnection userConnection) : base(account, edrpou, userConnection)
        {
            ExpressApiKey = (string)Terrasoft.Core.Configuration.SysSettings.GetValue(UserConnection, "BtcApiKeyExpressAnalysisYouControl");
            ExpressSuccessMessage = new LocalizableString();
            ExpressSuccessMessage.SetCultureValue(Uk, "Дані експрес-аналізу успішно оновлені.");
            ExpressSuccessMessage.SetCultureValue(En, "Express analysis data successfully updated.");
            ExpressErrorMessage = new LocalizableString();
            ExpressErrorMessage.SetCultureValue(Uk, "Помилка отримання даних з експрес-аналізу.");
            ExpressErrorMessage.SetCultureValue(En, "Error retrieving data from rapid analysis.");
            if (type != "Agressor")
                return;
            IsAgressor = true;
            ExpressSuccessMessage.SetCultureValue(Uk, "Дані експрес-аналізу на агресора успішно оновлені.");
            ExpressSuccessMessage.SetCultureValue(En, "Agressor express analysis data successfully updated.");
            
            ExpressErrorMessage.SetCultureValue(Uk, "Помилка отримання даних з експрес-аналізу на агрессора.");
            ExpressErrorMessage.SetCultureValue(En, "Error retrieving data from agressor rapid analysis.");
        }
        public override string CheckAccount()
        {
            if(IsAgressor)
                return ExpressAnalysisAggressors();
            return ExpressAnalysis();
        }
        private string ExpressAnalysisAggressors()
        {
            ExpressAnalysisObject responseObject = GetResponseObject(ApiKey, connectionAggressorsURI);

            if (responseObject.url == null)
                return ExpressErrorMessage;
				
            UpdateAccount("ExpressAnalysisAggressors", responseObject);

            foreach (var feature in responseObject.features)
            {
                AddOrUpdateFeature("BtcExpressAnalysisAggressorResults", feature);
            }
            return ExpressSuccessMessage;
        }
        private void UpdateAccount(string fromMethod, ExpressAnalysisObject responseObject)
        {
			Btech.Base.Log.BtcLogHelperBase.AddRecordLog("BtcYouScoreExpressAnalysisHelper.UpdateAccount.responseObject1", responseObject.actualDate.ToString() + " " + responseObject.code + " " +  responseObject.url + " " + responseObject.totalMaxCaution + " " + responseObject.totalAverageCaution + " " + responseObject.totalMinCaution + " " + responseObject.totalEmptyCaution + " " +  responseObject.expressAnalysisIndex, UserConnection); // логирование
            if (fromMethod == "ExpressAnalysis")
            {
                Account.SetColumnValue("BtcUpdateInformationDate", DateTime.Now);
                Account.SetColumnValue("BtcExpressAnalysisActualDate", responseObject.actualDate);
                Account.SetColumnValue("BtcExpressAnalysisIndex", responseObject.expressAnalysisIndex);
                Account.SetColumnValue("BtcExpressAnalysisUrl", responseObject.url);
                Account.SetColumnValue("BtcTotalMaxCaution", responseObject.totalMaxCaution);
                Account.SetColumnValue("BtcTotalAverageCaution", responseObject.totalAverageCaution);
            }
            else if (fromMethod == "ExpressAnalysisAggressors")
            {
				Btech.Base.Log.BtcLogHelperBase.AddRecordLog("BtcYouScoreExpressAnalysisHelper.UpdateAccount.responseObject2", responseObject.ToString(), UserConnection); // логирование
                Account.SetColumnValue("BtcUpdateInformationDate", DateTime.Now);
                Account.SetColumnValue("BtcCheckDate", responseObject.actualDate);
                Account.SetColumnValue("BtcResultAggressorOnYouControl", responseObject.url);
                Account.SetColumnValue("BtcNumImportantFactors", responseObject.maxCaution);
                Account.SetColumnValue("BtcNumberSuspiciousFactors", responseObject.averageCaution);
            }
            Account.Save(false);
        }
        public void AddOrUpdateFeature(string featureSchemaName, Feature feature)
        {
            if (feature.caution != "max" && feature.caution != "average")
                return;
            var newExpressAnalysisResults = BtcEntityHelperBase.GetOrCreateEntity(featureSchemaName,
                new Dictionary<string, object>{
                        {"BtcAccount", Account.PrimaryColumnValue},
                        {"BtcExpressAnalysisName", feature.featureName}
                }, UserConnection);
            newExpressAnalysisResults.SetColumnValue("BtcAccountId", Account.PrimaryColumnValue);
            newExpressAnalysisResults.SetColumnValue("BtcActualDate", feature.actualDate);
            newExpressAnalysisResults.SetColumnValue("BtcExpressAnalysisName", feature.featureName);
            newExpressAnalysisResults.SetColumnValue("BtcGroupName", feature.group);
            newExpressAnalysisResults.SetColumnValue("BtcPrompt", feature.prompt);

            if (feature.valueCode == 2)
                newExpressAnalysisResults.SetColumnValue("BtcFactorLevelId", new Guid("840a7f5d-b4ee-4e34-8ac6-159f3f0d045c"));//Особое внимание
            if (feature.valueCode == 1)
                newExpressAnalysisResults.SetColumnValue("BtcFactorLevelId", new Guid("4be22d25-f605-44a9-8e04-2971f05a8f25"));//Обратить внимание
            newExpressAnalysisResults.Save(false);
        }
        private string ExpressAnalysis()
        {

            ExpressAnalysisObject responseObject = GetResponseObject(ExpressApiKey, connectionURI);
            if (responseObject.url == null)
                return ExpressErrorMessage;
            UpdateAccount("ExpressAnalysis", responseObject);

            foreach (var feature in responseObject.features)
            {
                AddOrUpdateFeature("BtcExpressAnalysisResults", feature);
            }
            return ExpressSuccessMessage;
        }
        private ExpressAnalysisObject GetResponseObject(string apiKey, string connectionURI)
        {
            var request = HttpWebRequest.Create(connectionURI + Edrpou + "?showCurrentData=true&showPrompt=false&apiKey=" + apiKey) as HttpWebRequest;
            request.Method = "GET";
            request.Headers.Add("Authorization", "Bearer " + apiKey);
            request.ContentType = "application/json";


            using (var GetScoringResponse = (HttpWebResponse)request.GetResponse())
            {
                using (var reader = new StreamReader(GetScoringResponse.GetResponseStream()))
                {
                    string response = reader.ReadToEnd();
					Btech.Base.Log.BtcLogHelperBase.AddRecordLog("BtcYouScoreExpressAnalysisHelper.response", response, UserConnection); // логирование
                    return JsonConvert.DeserializeObject<ExpressAnalysisObject>(response);
                }
            }
        }

    }
    public class ExpressAnalysisObject
    {
        public DateTime actualDate { get; set; }
        public string code { get; set; }
        public string url { get; set; }
        public int totalMaxCaution { get; set; }
        public int maxCaution { get; set; }
        public int totalAverageCaution { get; set; }
        public int averageCaution { get; set; }
        public int totalMinCaution { get; set; }
        public int totalEmptyCaution { get; set; }
        public string expressAnalysisIndex { get; set; }
        public Feature[] features { get; set; }
    }

    public class Feature
    {
        public int featureId { get; set; }
        public string featureName { get; set; }
        public DateTime actualDate { get; set; }
        public string group { get; set; }
        public int groupId { get; set; }
        public string caution { get; set; }
        public string value { get; set; }
        public int valueCode { get; set; }
        public string prompt { get; set; }
        //public string data { get; set; }
    }
}
