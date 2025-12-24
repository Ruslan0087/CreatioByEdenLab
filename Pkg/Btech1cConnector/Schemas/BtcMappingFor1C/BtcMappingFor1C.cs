using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace Btech
{


	public interface IMaping1C
	{
		Dictionary<string, string> GetMaping(MapingConfig Config);
	
	}
	
	class BtcMappingFor1C : IMaping1C
	{
		public Dictionary<string, string> GetMaping(MapingConfig Config)
		{
			string TableName = "Mapping" + Config.TableBPM;
			Dictionary<string, string> Map = new Dictionary<string, string>();

			Type type = typeof(BtcMappingFor1C);
			object o = Activator.CreateInstance(type);
			//MethodInfo info = type.GetMethod(Table);
			MethodInfo info = type.GetMethod(TableName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Static);
			var q = info.Invoke(o, new object[] { Config });
			Map = (Dictionary<string, string>)q;
			return Map;
		}
		
		private static void MappingCurrency(MapingConfig Config)
        {
            Config.MapFor1C.Add("НаименованиеПолное", "Name");
            Config.MapFor1C.Add("Ссылка", "BtcGuid1C");
        }
        
		private static void MappingContact(MapingConfig Config)
		{
			Config.MapFor1C.Add("Наименование", "Name");
			Config.MapFor1C.Add("Ссылка", "BtcGuid1C");
			
			Config.DefaultValueDic.Add("AccountId","e308b781-3c5b-4ecb-89ef-5c1ed4da488e");
			Config.DefaultValueDic.Add("TypeId","60733efc-f36b-1410-a883-16d83cab0980");
		}
		
		private static void MappingAccount(MapingConfig Config)
		{
			Config.MapFor1C.Add("Наименование", "Name");
			Config.MapFor1C.Add("Ссылка", "BtcGuid1C");
			Config.MapFor1C.Add("НаименованиеПолное", "AlternativeName");
			Config.MapFor1C.Add("Код", "Code");
		}
		
		private static void MappingOrder(MapingConfig Config)
		{
			Config.MapFor1C.Add("Ссылка", "BtcGuid1C");
			Config.MapFor1C.Add("Номер", "Number");
			Config.MapFor1C.Add("ВалютаДокумента", "CurrencyId");
			Config.MapFor1C.Add("Контрагент", "AccountId");
			Config.MapFor1C.Add("СуммаДокумента", "Amount");
			Config.MapFor1C.Add("Ответственный", "OwnerId");
			Config.MapFor1C.Add("Дата", "Date");
			/*
			Config.MapFor1C.Add("Склад", "BtcWarehouseId");
			Config.MapFor1C.Add("Организация", "BtcOrganizationId");
			Config.MapFor1C.Add("ДоговорКонтрагента", "BtcContractId");
			Config.MapFor1C.Add("Подразделение", "BtcSubdivisionId");
			Config.MapFor1C.Add("Проведен", "BtcConducted");
			*/
			
			Config.MapForDic.Add("OwnerId", "Contact");
			Config.MapForDic.Add("CurrencyId", "Currency");
			Config.MapForDic.Add("AccountId", "Account");
			
			/*
			Config.MapForDic.Add("BtcWarehouseId", "Warehouse");
			Config.MapForDic.Add("BtcOrganizationId", "Account");
			Config.MapForDic.Add("BtcContractId", "Contract");
			Config.MapForDic.Add("BtcSubdivisionId", "BtcSubdivision");
			*/
			//Config.DefaultValueDic.Add("BtcOrderTypeId", "e2462121-1fbb-49b6-8bf4-1c4da8a9c642");
			
			Dictionary<string, Dictionary<string, string>> TabProduct = new Dictionary<string, Dictionary<string, string>>();

			MappingOrderProduct(TabProduct);
			Config.TabDic.Add("Товары", TabProduct);
			
		}

		public static void MappingOrderProduct(Dictionary<string, Dictionary<string, string>> TabProduct)
		{
			Dictionary<string, string> Main = new Dictionary<string, string>();

			Dictionary<string, string> MapFor1C = new Dictionary<string, string>();
			Dictionary<string, string> MapForDic = new Dictionary<string, string>();
			Dictionary<string, string> DefaultValueDic = new Dictionary<string, string>();
			//Dictionary<string, object> TabDic = new Dictionary<string, object>();
			MapFor1C.Add("Ссылка", "OrderId");
			MapFor1C.Add("Количество", "Quantity");
			MapFor1C.Add("Номенклатура", "ProductId");
			MapFor1C.Add("Цена", "Price");
			MapFor1C.Add("Сумма", "Amount");
			MapFor1C.Add("СуммаНДС", "TaxAmount");
			//MapFor1C.Add("Склад", "BtcWarehouseId");
			
			//MapForDic.Add("BtcWarehouseId", "Warehouse");
			MapForDic.Add("ProductId", "Product");
			MapForDic.Add("OrderId", "Order");

			Main.Add("Table", "OrderProduct");

			TabProduct.Add("Main", Main);
			TabProduct.Add("MapFor1C", MapFor1C);
			TabProduct.Add("MapForDic", MapForDic);
			TabProduct.Add("DefaultValueDic", DefaultValueDic);
		}
	}
   

}
