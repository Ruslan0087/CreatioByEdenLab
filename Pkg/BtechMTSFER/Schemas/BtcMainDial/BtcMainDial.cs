namespace Terrasoft.Configuration
{

	using Newtonsoft.Json;
	using Newtonsoft.Json.Linq;
	using System;
	using System.Collections.Generic;
	using System.Collections.ObjectModel;
	using System.Drawing;
	using System.Globalization;
	using System.IO;
	using System.Linq;
	using Terrasoft.Common;
	using Terrasoft.Core;
	using Terrasoft.Core.Configuration;
	using Terrasoft.Core.Entities;
	using Terrasoft.Core.Process;
	using Terrasoft.Core.Process.Configuration;
	using Btech.Base.Log;
	using Btech.Base.Entities;
	using Terrasoft.Configuration.ESN;
    using Terrasoft.Core.Factories;

	#region Class: BtcMainDial_BtechMTSFEREventsProcess

	public partial class BtcMainDial_BtechMTSFEREventsProcess<TEntity>
	{

		#region Methods: Public
		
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
		
		public virtual void BtcDeleting()
		{
            var productId = Entity.GetTypedColumnValue<Guid>("BtcNomenclatureId");
            var product = BtcEntityHelperBase.GetEntity("Product", productId, UserConnection);
            
            var lotId = Entity.GetTypedColumnValue<Guid>("BtcLotVNaboreId");
            var lot = BtcEntityHelperBase.GetEntity("BtcLot", lotId, UserConnection);
            
            if (product != null && lot != null)
            {
            	var productName = product.GetTypedColumnValue<string>("Name");
        		var message = $"Продукт видалено: {productName}";

        		SetToESNAboutChangeColumn(lot, message);
            }
		}
		
		public virtual void BtcInserting()
		{
            var productId = Entity.GetTypedColumnValue<Guid>("BtcNomenclatureId");
            var product = BtcEntityHelperBase.GetEntity("Product", productId, UserConnection);
            
            var lotId = Entity.GetTypedColumnValue<Guid>("BtcLotVNaboreId");
            var lot = BtcEntityHelperBase.GetEntity("BtcLot", lotId, UserConnection);
            
            if (product != null && lot != null)
            {
            	var productName = product.GetTypedColumnValue<string>("Name");
        		var message = $"Додано продукт: {productName}";
        		
        		SetToESNAboutChangeColumn(lot, message);
            }
		}
		
		public void RecalculateIfPriceWithPDVChanged()
		{
			var changedColumnValues = Entity.GetChangedColumnValues();
			if(changedColumnValues.Any(x=>x.Name == "Id"))
			{
				return;
			}
			if(changedColumnValues.Any(x=>x.Name == "BtcPeriodPlus") || changedColumnValues.Any(x=>x.Name == "BtcPeriod"))
			{
				var btcPeriod = Entity.GetTypedColumnValue<int>("BtcPeriod");//Период
				var btcPeriodPlus = Entity.GetTypedColumnValue<int>("BtcPeriodPlus");//Период плюс
				var btcInterval = btcPeriod+btcPeriodPlus;//Интервал
				Entity.SetColumnValue("BtcInterval", btcInterval);
			}
			if(changedColumnValues.Any(x=>x.Name == "BtcNacinca1") || changedColumnValues.Any(x=>x.Name == "BtcDiscountPercentage"))
			{
				var btcOldPrice = Entity.GetTypedColumnValue<double>("BtcOldPrice");//Базовая цена
				var btcDiscountPercentage = Entity.GetTypedColumnValue<double>("BtcDiscountPercentage");//% скидки
				var btcNacinca1 = Entity.GetTypedColumnValue<double>("BtcNacinca1");//% наценки
				var btcNacinca2 = (btcOldPrice/100)*btcNacinca1;//Сумма наценки
				var btcDiscountSum = (btcOldPrice/100)*btcDiscountPercentage;//Сумма скидки
                var btcPriceWithPDV = btcOldPrice - btcDiscountSum + btcNacinca2;//Цена с ПДВ

                Entity.SetColumnValue("BtcPriceWithPDV", btcPriceWithPDV);
                Entity.SetColumnValue("BtcNacinca2", btcNacinca2);
				Entity.SetColumnValue("BtcDiscountSum", btcDiscountSum);
			}
			if (changedColumnValues.Any(x=>x.Name == "BtcPriceWithPDV"))
			{
				var productId = Entity.GetTypedColumnValue<Guid>("BtcNomenclatureId");
				
				if (productId != Guid.Empty)
				{
					var btcOldPrice = Entity.GetTypedColumnValue<double>("BtcOldPrice");//Базовая цена
					var btcDiscountPercentage = Entity.GetTypedColumnValue<double>("BtcDiscountPercentage");//% скидки
					var btcNacinca1 = Entity.GetTypedColumnValue<double>("BtcNacinca1");//% наценки
					var btcPriceWithPDV = Entity.GetTypedColumnValue<double>("BtcPriceWithPDV");//Цена с ПДВ
					
					//Расчеты
					var btcDiscountSum = (btcOldPrice/100)*btcDiscountPercentage;//Сумма скидки
					var btcNacinca2 = (btcOldPrice/100)*btcNacinca1;//Сумма наценки
					if(btcPriceWithPDV <= 0 )
					{
						btcPriceWithPDV = btcOldPrice-btcDiscountSum+btcNacinca2;//Цена с ПДВ
					}
					
					var checkSingResult = btcOldPrice - btcPriceWithPDV;
					if(checkSingResult > 0)
					{
						btcDiscountSum = checkSingResult;
					}
					else if(checkSingResult < 0)
					{
						btcNacinca2 = -checkSingResult;
					}
					
					if(btcOldPrice != 0)
					{
						var calcDiffForNacinca = btcOldPrice - btcNacinca2;
						var calcDivForNacinca = calcDiffForNacinca / btcOldPrice;
						var nacinca = (1- calcDivForNacinca) * 100;
						Entity.SetColumnValue("BtcNacinca1",nacinca);//% наценки
						
						var calcDiffForDiscount = btcOldPrice - btcDiscountSum;
						var calcDivForDiscount = calcDiffForDiscount / btcOldPrice;
						var discount = (1- calcDivForDiscount) * 100;
						Entity.SetColumnValue("BtcDiscountPercentage",discount);//% скидки
					}
					if(btcDiscountSum > 0) Entity.SetColumnValue("BtcDiscountSum", btcDiscountSum);
					else Entity.SetColumnValue("BtcDiscountSum", 0);
						
					if(btcNacinca2 > 0) Entity.SetColumnValue("BtcNacinca2", btcNacinca2);
					else Entity.SetColumnValue("BtcNacinca2", 0);
				}
			}
		}
		public void RecalculateLotFields(bool delete = false)
		{
			var lotId = Entity.GetTypedColumnValue<Guid>("BtcLotVNaboreId");
			if (lotId != Guid.Empty)
			{
				var allLotProduct = BtcEntityHelperBase.GetEntities("BtcMainDial",
                new Dictionary<string, object>()
                { 
                    {"BtcLotVNabore", lotId} 
                }, UserConnection);
                
                double sum = 0;
                double sumDiscount = 0;
                double sumWithDiscount = 0;
                
                foreach (Entity product in allLotProduct)
            	{
            		if(!delete)
            		{
            			sum+=product.GetTypedColumnValue<double>("BtcOldPrice");
            			sumDiscount+=product.GetTypedColumnValue<double>("BtcDiscountSum");
            			sumWithDiscount+=product.GetTypedColumnValue<double>("BtcPriceWithPDV");
            		}
            		else
            		{
            			if(product.PrimaryColumnValue != Entity.PrimaryColumnValue)
            			{
            				sum+=product.GetTypedColumnValue<double>("BtcOldPrice");
            				sumDiscount+=product.GetTypedColumnValue<double>("BtcDiscountSum");
            				sumWithDiscount+=product.GetTypedColumnValue<double>("BtcPriceWithPDV");
            			}
            		}
            	}
            	var lotEntity = BtcEntityHelperBase.GetEntity("BtcLot", lotId, UserConnection, false);
            	if(sum > 0)
            	{
            		lotEntity.SetColumnValue("BtcLotSum", sum);
            	}
            	else
            	{
            		lotEntity.SetColumnValue("BtcLotSum", 0);
            	}
            	if(sumDiscount > 0)
            	{
            		lotEntity.SetColumnValue("BtcLotDiscount", sumDiscount);
            	}
            	else
            	{
            		lotEntity.SetColumnValue("BtcLotDiscount", 0);
            	}
                if(sumWithDiscount > 0)
            	{
            		lotEntity.SetColumnValue("BtcLotSumWithDiscount", sumWithDiscount);
            	}
            	else
            	{
            		lotEntity.SetColumnValue("BtcLotSumWithDiscount", 0);
            	}
            	lotEntity.Save(false);
            	
            	var userId = UserConnection.CurrentUser.Id;
				var messageJson = JsonConvert.SerializeObject(new {userId = userId });
				
				Terrasoft.Configuration.MsgChannelUtilities.PostMessageToAll("BtcMTSFERLotReload", messageJson);
			}
		}
		public void RecalculateAllFields()
		{
			var productId = Entity.GetTypedColumnValue<Guid>("BtcNomenclatureId");
			if (productId != Guid.Empty)
			{
				var productEntity = BtcEntityHelperBase.GetEntity("Product", productId,new List<string>{"BtcLeadProduct.Code"}, UserConnection);
				var vatId = productEntity.GetTypedColumnValue<Guid>("BtcVATId");
				
				var btcOldPrice = Entity.GetTypedColumnValue<double>("BtcOldPrice");//Базовая цена
				var btcDiscountPercentage = Entity.GetTypedColumnValue<double>("BtcDiscountPercentage");//% скидки
				var btcNacinca1 = Entity.GetTypedColumnValue<double>("BtcNacinca1");//% наценки
				var btcPriceWithPDV = Entity.GetTypedColumnValue<double>("BtcPriceWithPDV");//Цена с ПДВ
				var unitProduct = productEntity.GetTypedColumnValue<Guid>("UnitId");//Базовая еденица измерения
				double btcDiscountSum;
				double btcNacinca2;
				
				if (btcOldPrice != btcPriceWithPDV && btcNacinca1 == 0 && btcDiscountPercentage == 0)
				{
					var difPrice = btcOldPrice - btcPriceWithPDV;
					if (difPrice > 0)
					{
						btcDiscountPercentage = (difPrice*100)/btcOldPrice;
					}
					else
					{
						btcNacinca1 = (-difPrice*100)/btcOldPrice;
					}
				}
				if(btcDiscountPercentage != 0)
				{
					btcDiscountSum = (btcOldPrice/100)*btcDiscountPercentage;//Сумма скидки
				}
				else
				{
					btcDiscountSum = Entity.GetTypedColumnValue<double>("BtcDiscountSum");
				}
				if(btcNacinca1 != 0)
				{
					btcNacinca2 = (btcOldPrice/100)*btcNacinca1;//Сумма наценки
				}
				else
				{
					btcNacinca2 = Entity.GetTypedColumnValue<double>("BtcNacinca2");
					if(btcNacinca2 != 0)
					{
						btcNacinca1 = btcNacinca2/(btcOldPrice/100);
						Entity.SetColumnValue("BtcNacinca1", btcNacinca1);
					}
				}
				
				btcPriceWithPDV = btcOldPrice-btcDiscountSum+btcNacinca2;//Цена с ПДВ
				if(btcDiscountSum == 0 && btcNacinca2 == 0)
				{
					var checkSingResult = btcOldPrice - btcPriceWithPDV;
					if(checkSingResult > 0)
					{
						btcDiscountSum = checkSingResult;
					}
					else if(checkSingResult < 0)
					{
						btcNacinca2 = -checkSingResult;
					}
				}
				if (vatId!=Guid.Empty)
				{
					var vatEntity = BtcEntityHelperBase.GetEntity("BtcVAT", vatId, UserConnection);
					var vatValue = vatEntity.GetTypedColumnValue<double>("BtcVATValue");//Значение ПДВ из спр(0/0/20)
				}
				Entity.SetColumnValue("BtcLotUnitId", unitProduct);
				if(btcOldPrice != 0)
				{
					var calcDiffForNacinca = btcOldPrice - btcNacinca2;
					var calcDivForNacinca = calcDiffForNacinca / btcOldPrice;
					var nacinca = (1- calcDivForNacinca) * 100;
					Entity.SetColumnValue("BtcNacinca1",nacinca);//% наценки
					
				}
				if (btcDiscountSum > 0) Entity.SetColumnValue("BtcDiscountSum", btcDiscountSum);
				else Entity.SetColumnValue("BtcDiscountSum", 0);
					
				if (btcNacinca2 > 0) Entity.SetColumnValue("BtcNacinca2", btcNacinca2);
				else Entity.SetColumnValue("BtcNacinca2", 0);
				
				var userId = UserConnection.CurrentUser.Id;
				var messageJson = JsonConvert.SerializeObject(new {userId = userId });
				
				Terrasoft.Configuration.MsgChannelUtilities.PostMessageToAll("BtcMTSFERLotReload", messageJson);
			}
		}
		
		#endregion

	}

	#endregion

}

