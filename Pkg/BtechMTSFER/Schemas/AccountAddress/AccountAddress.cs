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

	#region Class: AccountAddress_BtechMTSFEREventsProcess

	public partial class AccountAddress_BtechMTSFEREventsProcess<TEntity>
	{

		#region Methods: Public
		public void OnSaving()
		{
			var changedColumnValues = Entity.GetChangedColumnValues();
			if(changedColumnValues.Any(x=>x.Name == "Id"))
			{
				return;
			}
			Guid contactId = UserConnection.CurrentUser.ContactId;
			if(contactId == Guid.Empty)
			{
				throw new Exception("User contact Id is empty!");
			}
            var contactEnt = BtcEntityHelperBase.GetEntity("Contact", contactId, UserConnection);
            string contactName = contactEnt.GetTypedColumnValue<string>("Name");
            var accountId = Entity.GetTypedColumnValue<Guid>("AccountId");
            if(accountId != Guid.Empty)
            {
            	var accountForESN = BtcEntityHelperBase.GetEntity("Account", accountId, UserConnection);
            	if(changedColumnValues.Any(x=>x.Name == "AddressTypeId"))
				{
					var newAddressTypeId = Entity.GetTypedColumnValue<Guid>("AddressTypeId");
					var oldAddressTypeId = Entity.GetTypedOldColumnValue<Guid>("AddressTypeId");
					if(newAddressTypeId != Guid.Empty && oldAddressTypeId != Guid.Empty)
					{
						var newAddressTypeEntity = BtcEntityHelperBase.GetEntity("AddressType", newAddressTypeId, UserConnection);
						var oldAddressTypeEntity = BtcEntityHelperBase.GetEntity("AddressType", oldAddressTypeId, UserConnection);
						
						string message = $"Користувачем {contactName} було змінено Тип адреси контрагента з: {oldAddressTypeEntity.GetTypedOldColumnValue<string>("Name")}, на: {newAddressTypeEntity.GetTypedOldColumnValue<string>("Name")}";
						SetToESNAboutChangeColumn(accountForESN, message);
					}
					else if(newAddressTypeId != Guid.Empty && oldAddressTypeId == Guid.Empty)
					{
						var newAddressTypeEntity = BtcEntityHelperBase.GetEntity("AddressType", newAddressTypeId, UserConnection);
						
						string message = $"Користувачем {contactName} було встановлено Тип адреси контрагента на: {newAddressTypeEntity.GetTypedOldColumnValue<string>("Name")}";
						SetToESNAboutChangeColumn(accountForESN, message);
					}
					else if(newAddressTypeId == Guid.Empty && oldAddressTypeId != Guid.Empty)
					{
						var oldAddressTypeEntity = BtcEntityHelperBase.GetEntity("AddressType", oldAddressTypeId, UserConnection);
						
						string message = $"Користувачем {contactName} було очищено значення Типу адреси контрагента, значення до очищення: {oldAddressTypeEntity.GetTypedOldColumnValue<string>("Name")}";
						SetToESNAboutChangeColumn(accountForESN, message);
					}
				}
				if(changedColumnValues.Any(x=>x.Name == "Address"))
				{
					var newAddress = Entity.GetTypedColumnValue<string>("Address");
					var oldAddress = Entity.GetTypedOldColumnValue<string>("Address");
					var newAddressTypeId = Entity.GetTypedColumnValue<Guid>("AddressTypeId");
					if(newAddressTypeId != Guid.Empty)
					{
						var newAddressTypeEntity = BtcEntityHelperBase.GetEntity("AddressType", newAddressTypeId, UserConnection);
						string message = $"Користувачем {contactName} було змінено адресу {newAddressTypeEntity.GetTypedOldColumnValue<string>("Name")} з: {oldAddress}, на: {newAddress}";
						SetToESNAboutChangeColumn(accountForESN, message);
					}
					else
					{
						string message = $"Користувачем {contactName} було змінено адресу з: {oldAddress}, на: {newAddress}";
						SetToESNAboutChangeColumn(accountForESN, message);
					}
				}
				if(changedColumnValues.Any(x=>x.Name == "CityId"))
				{
					var newCityId = Entity.GetTypedColumnValue<Guid>("CityId");
					var oldCityId = Entity.GetTypedOldColumnValue<Guid>("CityId");
					if(newCityId != Guid.Empty && oldCityId != Guid.Empty)
					{
						var newCityEntity = BtcEntityHelperBase.GetEntity("City", newCityId, UserConnection);
						var oldCityEntity = BtcEntityHelperBase.GetEntity("City", oldCityId, UserConnection);
						
						string message = $"Користувачем {contactName} було змінено Місто контрагента з: {oldCityEntity.GetTypedOldColumnValue<string>("Name")}, на: {newCityEntity.GetTypedOldColumnValue<string>("Name")}";
						SetToESNAboutChangeColumn(accountForESN, message);
					}
					else if(newCityId != Guid.Empty && oldCityId == Guid.Empty)
					{
						var newCityEntity = BtcEntityHelperBase.GetEntity("City", newCityId, UserConnection);
						
						string message = $"Користувачем {contactName} було встановлено Місто контрагента: {newCityEntity.GetTypedOldColumnValue<string>("Name")}";
						SetToESNAboutChangeColumn(accountForESN, message);
					}
					else if(newCityId == Guid.Empty && oldCityId != Guid.Empty)
					{
						var oldCityEntity = BtcEntityHelperBase.GetEntity("City", oldCityId, UserConnection);
						
						string message = $"Користувачем {contactName} було очищено значення Міста контрагента, значення до очищення: {oldCityEntity.GetTypedOldColumnValue<string>("Name")}";
						SetToESNAboutChangeColumn(accountForESN, message);
					}
				}
				if(changedColumnValues.Any(x=>x.Name == "CountryId"))
				{
					var newCountryId = Entity.GetTypedColumnValue<Guid>("CountryId");
					var oldCountryId = Entity.GetTypedOldColumnValue<Guid>("CountryId");
					if(newCountryId != Guid.Empty && oldCountryId != Guid.Empty)
					{
						var newCountryEntity = BtcEntityHelperBase.GetEntity("Country", newCountryId, UserConnection);
						var oldCountryEntity = BtcEntityHelperBase.GetEntity("Country", oldCountryId, UserConnection);
						
						string message = $"Користувачем {contactName} було змінено Країну контрагента з: {oldCountryEntity.GetTypedOldColumnValue<string>("Name")}, на: {newCountryEntity.GetTypedOldColumnValue<string>("Name")}";
						SetToESNAboutChangeColumn(accountForESN, message);
					}
					else if(newCountryId != Guid.Empty && oldCountryId == Guid.Empty)
					{
						var newCountryEntity = BtcEntityHelperBase.GetEntity("Country", newCountryId, UserConnection);
						
						string message = $"Користувачем {contactName} було встановлено Країну контрагента: {newCountryEntity.GetTypedOldColumnValue<string>("Name")}";
						SetToESNAboutChangeColumn(accountForESN, message);
					}
					else if(newCountryId == Guid.Empty && oldCountryId != Guid.Empty)
					{
						var oldCountryEntity = BtcEntityHelperBase.GetEntity("Country", oldCountryId, UserConnection);
						
						string message = $"Користувачем {contactName} було очищено значення Країни контрагента, значення до очищення: {oldCountryEntity.GetTypedOldColumnValue<string>("Name")}";
						SetToESNAboutChangeColumn(accountForESN, message);
					}
				}
				if(changedColumnValues.Any(x=>x.Name == "RegionId"))
				{
					var newRegionId = Entity.GetTypedColumnValue<Guid>("RegionId");
					var oldRegionId = Entity.GetTypedOldColumnValue<Guid>("RegionId");
					if(newRegionId != Guid.Empty && oldRegionId != Guid.Empty)
					{
						var newRegionEntity = BtcEntityHelperBase.GetEntity("Region", newRegionId, UserConnection);
						var oldRegionEntity = BtcEntityHelperBase.GetEntity("Region", oldRegionId, UserConnection);
						
						string message = $"Користувачем {contactName} було змінено Область контрагента з: {oldRegionEntity.GetTypedOldColumnValue<string>("Name")}, на: {newRegionEntity.GetTypedOldColumnValue<string>("Name")}";
						SetToESNAboutChangeColumn(accountForESN, message);
					}
					else if(newRegionId != Guid.Empty && oldRegionId == Guid.Empty)
					{
						var newRegionEntity = BtcEntityHelperBase.GetEntity("Region", newRegionId, UserConnection);
						
						string message = $"Користувачем {contactName} було встановлено Область контрагента: {newRegionEntity.GetTypedOldColumnValue<string>("Name")}";
						SetToESNAboutChangeColumn(accountForESN, message);
					}
					else if(newRegionId == Guid.Empty && oldRegionId != Guid.Empty)
					{
						var oldRegionEntity = BtcEntityHelperBase.GetEntity("Region", oldRegionId, UserConnection);
						
						string message = $"Користувачем {contactName} було очищено значення Області контрагента, значення до очищення: {oldRegionEntity.GetTypedOldColumnValue<string>("Name")}";
						SetToESNAboutChangeColumn(accountForESN, message);
					}
				}
				if(changedColumnValues.Any(x=>x.Name == "Zip"))
				{
					var newZip = Entity.GetTypedColumnValue<string>("Zip");
					var oldZip = Entity.GetTypedOldColumnValue<string>("Zip");
					
					string message = $"Користувачем {contactName} було змінено Індекс контрагента з: {oldZip}, на: {newZip}";
					SetToESNAboutChangeColumn(accountForESN, message);
				}
            }
            
		}
		public void SetToESNAboutChangeColumn(Entity currentEntity, string message)
		{
			var centerFactory = ClassFactory.Get<IEsnCenterFactory>();
			var esnCenter = centerFactory.CreateEsnCenter(UserConnection);

			var esnMessage = new EsnWriteMessageDTO()
			{
				SchemaUId = currentEntity.Schema.UId,
				EntityId = currentEntity.PrimaryColumnValue,
				Message = message
			};
			esnCenter.PostMessage(esnMessage);
		}
		#endregion

	}

	#endregion

}

