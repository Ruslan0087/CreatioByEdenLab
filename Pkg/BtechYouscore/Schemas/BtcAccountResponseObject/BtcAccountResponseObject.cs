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
using Btech.Base.Entities;
using System.Security.Cryptography.X509Certificates;
using Terrasoft.IO;

namespace Btech.YouControl
{
    interface IAccountResponseObject
    {
        string GetDirector();
        string GetAddress();
        string GetContractorType();
        void UpdateAccount(ref Entity accountEntity, UserConnection UserConnection);
    }
    public class FreeAccountResponseObject: BtcAccountResponseObject, IAccountResponseObject
    {
        public string name { get; set; }
        public string shortName { get; set; }
        public string director { get; set; }
        public Economicactivity economicActivity { get; set; }
        public string[] founders { get; set; }
        public DateTime registrationDate { get; set; }
        void IAccountResponseObject.UpdateAccount(ref Entity accountEntity, UserConnection userConnection)
        {
            UserConnection = userConnection;
            if(string.IsNullOrWhiteSpace(shortName))
                shortName = name;
            SetDefaultAccountValues(ref accountEntity, name, shortName, director);
            accountEntity.Save(false);
        }
        string IAccountResponseObject.GetContractorType() => contractorType;
        string IAccountResponseObject.GetDirector() => director;
        string IAccountResponseObject.GetAddress() => address;
    }
    public class BtcAccountResponseObject
    {
        protected UserConnection UserConnection;
        public string address { get; set; }
        public string status { get; set; }
        public DateTime actualDate { get; set; }
        public string legalForm { get; set; }
        public string contractorType { get; set; }
        protected void SetDefaultAccountValues(ref Entity accountEntity, string fullName, string name, string contactPerson)
        {
            accountEntity.SetColumnValue("BtcUpdateInformationDate", DateTime.Now);
            accountEntity.SetColumnValue("BtcFullName", fullName);
			if(!string.IsNullOrWhiteSpace(name))
			{
            	accountEntity.SetColumnValue("Name", name);
			}
			else if(!string.IsNullOrWhiteSpace(fullName))
			{
				accountEntity.SetColumnValue("Name", fullName);
			}
            accountEntity.SetColumnValue("Address", address);
            accountEntity.SetColumnValue("BtcStatus", status);
            accountEntity.SetColumnValue("BtcActualDate", actualDate);
            accountEntity.SetColumnValue("BtcNameContactPerson", contactPerson);
        }
        protected Guid SetLegalForm()
        {
            if (legalForm.Length <2)
                throw new Exception("--");
            var legalFormEntity = BtcEntityHelperBase.GetEntity("BtcLegalForm", "Name", legalForm, UserConnection);
            if (legalFormEntity != null)
                return legalFormEntity.PrimaryColumnValue;
            
            legalFormEntity = BtcEntityHelperBase.CreateEntity("BtcLegalForm", UserConnection);
            legalFormEntity.SetColumnValue("Name", legalForm);
            legalFormEntity.Save(false);
            return legalFormEntity.PrimaryColumnValue;
        }
        protected Guid SetContractorType()
        {
            var contractorTypeEntity = BtcEntityHelperBase.GetEntity("BtcTypesPerson", "Name", contractorType, UserConnection);
            if (contractorTypeEntity != null)
                return contractorTypeEntity.PrimaryColumnValue;
            
            contractorTypeEntity = BtcEntityHelperBase.CreateEntity("BtcTypesPerson", UserConnection);
            contractorTypeEntity.SetColumnValue("Name", contractorType);
            contractorTypeEntity.Save(false);
            return contractorTypeEntity.PrimaryColumnValue;
        }
    }
	
	//"Юридична особа (ЮО)"
    public class LegalNotAuthorityAccountResponseObject : BtcAccountResponseObject, IAccountResponseObject
    {
        public Name name { get; set; }
		public Nameinenglish nameInEnglish { get; set; }
        public Signer[] signers { get; set; }
        void IAccountResponseObject.UpdateAccount(ref Entity accountEntity, UserConnection userConnection)
        {
            UserConnection = userConnection;
            SetDefaultAccountValues(ref accountEntity, name.fullName, name.shortName, Array.Find(signers, signer => signer.role.Equals("керівник"))?.name);
            try
            {
				if(nameInEnglish != null)
				{
					accountEntity.SetColumnValue("BtcEnglishShortName", nameInEnglish.shortName);
					accountEntity.SetColumnValue("BtcEnglishFullName", nameInEnglish.fullName);
				}
                accountEntity.SetColumnValue("BtcLegalFormLookupId", SetLegalForm());
            }
            catch (Exception e){
                if(e.Message != "--")
                    throw e;
            }
            accountEntity.SetColumnValue("BtcTypesPersonLookupId", SetContractorType());
            accountEntity.Save(false);

        }
        string IAccountResponseObject.GetContractorType() => contractorType;
        string IAccountResponseObject.GetDirector() => Array.Find(signers, signer => signer.role.Equals("керівник")).name;
        string IAccountResponseObject.GetAddress() => address;
    }
    //"Орган влади (ОВ)"
    public class LegalAccountResponseObject : BtcAccountResponseObject, IAccountResponseObject
    {
        public Name name { get; set; }
        public Signer[] signers { get; set; }
        void IAccountResponseObject.UpdateAccount(ref Entity accountEntity, UserConnection userConnection)
        {
            UserConnection = userConnection;
            SetDefaultAccountValues(ref accountEntity, name.fullName, name.shortName, Array.Find(signers, signer => signer.role.Equals("керівник"))?.name);
            try
            {
                accountEntity.SetColumnValue("BtcLegalFormLookupId", SetLegalForm());
            }
            catch (Exception e){
                if(e.Message != "--")
                    throw e;
            }
            accountEntity.SetColumnValue("BtcTypesPersonLookupId", SetContractorType());
            accountEntity.Save(false);

        }
        string IAccountResponseObject.GetContractorType() => contractorType;
        string IAccountResponseObject.GetDirector() => Array.Find(signers, signer => signer.role.Equals("керівник")).name;
        string IAccountResponseObject.GetAddress() => address;
    }
    //"Фізична особа-підприємець (ФОП)" "Відокремлений підрозділ (ВП)"
    public class FOPAccountResponseObject : BtcAccountResponseObject, IAccountResponseObject
    {
        public string name { get; set; }
        public Signer signer { get; set; } //У "Фізична особа-підприємець (ФОП)" нет данного поля
        void IAccountResponseObject.UpdateAccount(ref Entity accountEntity, UserConnection userConnection)
        {
            UserConnection = userConnection;
            string contactPerson = name;
            if (contractorType.Equals("Відокремлений підрозділ (ВП)"))
                contactPerson = signer.name;
            SetDefaultAccountValues(ref accountEntity, name, name, contactPerson);
            try
            {
                accountEntity.SetColumnValue("BtcLegalFormLookupId", SetLegalForm());
            }
            catch (Exception e)
            {
            }
            accountEntity.SetColumnValue("BtcTypesPersonLookupId", SetContractorType());
            accountEntity.Save(false);

        }
        string IAccountResponseObject.GetContractorType() => contractorType;
        string IAccountResponseObject.GetAddress() => address;
        string IAccountResponseObject.GetDirector()
        {
            if (contractorType.Equals("Відокремлений підрозділ (ВП)"))
                return signer.name;
            return name;
        }
    }
    public class YouScoreEDRPOU
    {
        public string Ref { get; set; }
        public string Description { get; set; }
    }
	
	public class Nameinenglish
    {
        public string fullName { get; set; }
        public string shortName { get; set; }
    }
	
    public class Economicactivity
    {
        public string code { get; set; }
        public string description { get; set; }
    }

   
    public class Name
    {
        public string fullName { get; set; }
        public string shortName { get; set; }
    }
    public class Signer
    {
        public string name { get; set; }
        public string role { get; set; }
    }
}
