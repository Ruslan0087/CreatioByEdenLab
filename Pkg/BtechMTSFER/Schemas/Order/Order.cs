namespace Terrasoft.Configuration
{

	using DataContract = Terrasoft.Nui.ServiceModel.DataContract;
	using Newtonsoft.Json;
	using Newtonsoft.Json.Linq;
	using System;
	using System.Collections.Generic;
	using System.Collections.ObjectModel;
	using System.Data;
	using System.Drawing;
	using System.Globalization;
	using System.IO;
	using System.Linq;
	using Terrasoft.Common;
	using Terrasoft.Common.Json;
	using Terrasoft.Configuration;
	using Terrasoft.Core;
	using Terrasoft.Core.Configuration;
	using Terrasoft.Core.DB;
	using Terrasoft.Core.DcmProcess;
	using Terrasoft.Core.Entities;
	using Terrasoft.Core.Factories;
	using Terrasoft.Core.Process;
	using Terrasoft.Core.Process.Configuration;
	using Terrasoft.GlobalSearch.Indexing;
	using Terrasoft.UI.WebControls.Controls;
	using Terrasoft.UI.WebControls.Utilities.Json.Converters;
	using Btech.Base.Entities;
	using Btech.Base.Log;
	using Terrasoft.Configuration.ESN;
    using Terrasoft.Core.Factories;

	#region Class: Order_BtechMTSFEREventsProcess

	public partial class Order_BtechMTSFEREventsProcess<TEntity>
	{

		#region Methods: Public
		public void SetPaymentSum()
		{
			var amount = Entity.GetTypedColumnValue<double>("Amount");
			var sum1 = amount*0.4;
			var sum2 = amount*0.4;
			var sum3 = amount*0.2;
			Entity.SetColumnValue("BtcPayment1",sum1);
			Entity.SetColumnValue("BtcPayment2",sum2);
			Entity.SetColumnValue("BtcPayment3",sum3);
		}
		
		public void CalcPaymentPercent()
		{
			var paymentAmount = Entity.GetTypedColumnValue<double>("PaymentAmount");
			var amount = Entity.GetTypedColumnValue<double>("Amount");
			if(amount != 0)
			{
				var paymentPercent = (1 - ((amount-paymentAmount)/amount))*100;
				Entity.SetColumnValue("BtcPaymentPercent", paymentPercent);
			}
		}
		public void SetContactMainEmail(Guid contactId)
		{
			var contactCommunicationEntity = BtcEntityHelperBase.GetEntity("ContactCommunication",
            	new Dictionary<string, object>()
            	{ 
            	    {"CommunicationType", new Guid("3f2d0f43-eab9-4025-8a87-6936abe598fd")},//Email основний
            	    {"Contact", contactId}
            	}, UserConnection);
            if(contactCommunicationEntity != null)
            {
            	Entity.SetColumnValue("BtcContactEmailLookId", contactCommunicationEntity.PrimaryColumnValue);
            }
            else
            {
            	Entity.SetColumnValue("BtcContactEmailLookId", null);
            }
		}
		
		public void CheckChangeColumn()
		{
			Entity.LoadLookupDisplayValues();
			var changedColumnValues = Entity.GetChangedColumnValues();
			var paymentMethodId = Entity.GetTypedColumnValue<Guid>("BtcPaymentMethodId");
			if (paymentMethodId == new Guid("2a23de6e-8b64-44d6-9498-49e093603136"))
			{
				SetPaymentSum();
			}
			if (changedColumnValues.Any(x => x.Name == "BtcPaymentMethodId"))
			{
				if(paymentMethodId == new Guid("2a23de6e-8b64-44d6-9498-49e093603136"))//Оплата частинами
				{
					Entity.SetColumnValue("BtcPlanDate", null);
					Entity.SetColumnValue("BtcStatusGLId", null);
					Entity.SetColumnValue("BtcDateGaranty", null);
				}
				else if(paymentMethodId == new Guid("471e65d3-b9fe-4b5d-8d33-dd46a770f21f"))//Післяплата
				{
					Entity.SetColumnValue("BtcStatusAgreementId", null);
					Entity.SetColumnValue("BtcPlanDate", null);
					Entity.SetColumnValue("BtcDatePaymentOfParts1", null);
					Entity.SetColumnValue("BtcDatePaymentOfParts2", null);
					Entity.SetColumnValue("BtcDatePaymentOfParts3", null);
					Entity.SetColumnValue("BtcPayment1", 0);
					Entity.SetColumnValue("BtcPayment2", 0);
					Entity.SetColumnValue("BtcPayment3", 0);
				}
				else
				{
					Entity.SetColumnValue("BtcStatusGLId", null);
					Entity.SetColumnValue("BtcDateGaranty", null);
					Entity.SetColumnValue("BtcDatePaymentOfParts1", null);
					Entity.SetColumnValue("BtcDatePaymentOfParts2", null);
					Entity.SetColumnValue("BtcDatePaymentOfParts3", null);
					Entity.SetColumnValue("BtcPayment1", 0);
					Entity.SetColumnValue("BtcPayment2", 0);
					Entity.SetColumnValue("BtcPayment3", 0);
				}
			}
			changedColumnValues = Entity.GetChangedColumnValues().ToList();
			if (changedColumnValues.Any(x => x.Name == "ContactId"))
			{
				var contactId = Entity.GetTypedColumnValue<Guid>("ContactId");
				if (contactId == Guid.Empty)
				{
					Entity.SetColumnValue("BtcContactEmailLookId", null);
				}
				else
				{
					SetContactMainEmail(contactId);
				}
			}
			if (changedColumnValues.Any(x => x.Name == "Id"))
			{
				return;
			}
			if (changedColumnValues.Any(x => x.Name == "BtcDatePaymentOfParts1" ||
                                            x.Name == "BtcDatePaymentOfParts2" ||
                                            x.Name == "BtcDatePaymentOfParts3" ||
                                            x.Name == "BtcDateGaranty" ||
                                            x.Name == "BtcPlanDate" ||
                                            x.Name == "BtcContractDate" ||
                                            x.Name == "OwnerId"))
			{
				SetDateInContract();
			}
			if (changedColumnValues.Any(x => x.Name == "Amount"))
			{
				var contracts = BtcEntityHelperBase.GetEntities("Contract",
            	    new Dictionary<string, object>
            	    { 
            	        {"BtcOrder", Entity.PrimaryColumnValue}
            	    }, UserConnection);
            
            	foreach(var contract in contracts)
            	{
            		var orderProducts = BtcEntityHelperBase.GetEntities("OrderProduct",
            			new Dictionary<string, object>
            			{ 
            			    {"Contract", contract.PrimaryColumnValue}
            			}, UserConnection);
            		var sum = orderProducts.Sum(x => x.GetTypedColumnValue<double>("Amount"));
            		var sumTax = orderProducts.Sum(x => x.GetTypedColumnValue<double>("TaxAmount"));
            		contract.SetColumnValue("BtcSumm", sum);
            		contract.SetColumnValue("BtcPDVSumm", sumTax);
            		contract.SetColumnValue("BtcSummWithoutPDV", sum - sumTax);
            		contract.Save(false);
            	}
			}
		}
		public void SetDateInContract()
		{
			var contracts = BtcEntityHelperBase.GetEntities("Contract",
            	new Dictionary<string, object>
            	{ 
            	    {"BtcOrder", Entity.PrimaryColumnValue}
            	}, UserConnection);

            foreach(var contract in contracts)
            {
            	contract.SetColumnValue("BtcPaymentDate1",Entity.GetTypedColumnValue<DateTime>("BtcDatePaymentOfParts1"));
            	contract.SetColumnValue("BtcPaymentDate2",Entity.GetTypedColumnValue<DateTime>("BtcDatePaymentOfParts2"));
            	contract.SetColumnValue("BtcPaymentDate3",Entity.GetTypedColumnValue<DateTime>("BtcDatePaymentOfParts3"));
            	contract.SetColumnValue("BtcPaymentDatePostoplata",Entity.GetTypedColumnValue<DateTime>("BtcDateGaranty"));
            	contract.SetColumnValue("BtcPaymentDateAvans",Entity.GetTypedColumnValue<DateTime>("BtcPlanDate"));
            	contract.SetColumnValue("EndDate",Entity.GetTypedColumnValue<DateTime>("BtcContractDate"));
                contract.SetColumnValue("OwnerId", Entity.GetColumnValue("OwnerId"));
            	contract.Save(false);
            }
		}
		public override bool ChangeStatus()
		{
			return true;
		}
		#endregion

	}

	#endregion

}

