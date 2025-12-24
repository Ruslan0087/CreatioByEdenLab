namespace Terrasoft.Configuration
{
	using System;
	using System.CodeDom.Compiler;
	using System.Collections.Generic;
	using System.Data;
	using System.Linq;
	using System.Runtime.Serialization;
	using System.ServiceModel;
	using System.ServiceModel.Web;
	using System.ServiceModel.Activation;
	using System.Text;
	using System.Text.RegularExpressions;
	using System.Web;
	using Terrasoft.Common;
	using Terrasoft.Core;
	using Terrasoft.Core.DB;
	using Terrasoft.Core.Entities;
	using Terrasoft.Core.Packages;
	using Terrasoft.Core.Factories;
	using Btech.Base.NumberConvertors;

	// Атрибут с именем макроса [CurrentDate].
	[ExpressionConverterAttribute("BtcNumberToUkrStr")]
	// Класс должен реализовывать интерфейс IExpressionConverter.
	class BtcNumberToUkrStrConverter : IExpressionConverter
	{
		private UserConnection _userConnection;

		// Реализация метода Evaluate интерфейса IExpressionConverter.
		public string Evaluate(object value, string arguments = "")
		{
			try
			{
				var strValue = (string)value;
				
				var intValue = (int)Convert.ToDouble(strValue);
				
				return BtcNumberToStrConvertorHelper.GetInstance().ConvertNumberToUkrStr(intValue);
			}
			catch (Exception err)
			{
				return err.Message + "; Type: " + value.GetType().ToString();
			}
		}
		
		
	}
	[ExpressionConverterAttribute("BtcNumberToUkrStrVsPenni")]
	// Класс должен реализовывать интерфейс IExpressionConverter.
	class BtcNumberToUkrStrConverterVsPenni : IExpressionConverter
	{
		private UserConnection _userConnection;

		// Реализация метода Evaluate интерфейса IExpressionConverter.
		public string Evaluate(object value, string arguments = "")
		{
			try
			{
				var strValue = (string)value;
				
				var doubleValue = Convert.ToDouble(strValue);
				
				var intValue = (int)Convert.ToDouble(strValue);
				
				var penniInValue = (doubleValue - intValue) * 100;

				string penni = null;

				if (penniInValue < 10)
				{
					penni = $"0{Math.Round(penniInValue, 0)}";
				}
				else if (penniInValue >= 10 && penniInValue < 100)
				{
					penni = $"{Math.Round(penniInValue, 0)}";
				}
				return $"{BtcNumberToStrConvertorHelper.GetInstance().ConvertNumberToUkrStr(intValue)} гривні "+$"{penni} копійок";
			}
			catch (Exception err)
			{
				return err.Message + "; Type: " + value.GetType().ToString();
			}
		}
		
		
	}

    [ExpressionConverterAttribute("EdlNumberToUkrStrVsPenni")]
    class EdlNumberToUkrStrConverterVsPenni : IExpressionConverter
    {
        public string Evaluate(object value, string arguments = "")
        {
            try
            {
                var strValue = (string)value;

                var doubleValue = Convert.ToDouble(strValue);

                var intValue = (int)Convert.ToDouble(strValue);

                var penniInValue = (doubleValue - intValue) * 100;

                string penni = null;

                if (penniInValue < 10)
                {
                    penni = $"0{Math.Round(penniInValue, 0)}";
                }
                else if (penniInValue >= 10 && penniInValue < 100)
                {
                    penni = $"{Math.Round(penniInValue, 0)}";
                }

                var result = $"{BtcNumberToStrConvertorHelper.GetInstance().ConvertNumberToUkrStr(intValue)} грн. " + $"{penni} коп.";

                return char.ToUpper(result[0]) + result.Substring(1).ToLower();
            }
            catch (Exception err)
            {
                return err.Message + "; Type: " + value.GetType().ToString();
            }
        }
    }
}
