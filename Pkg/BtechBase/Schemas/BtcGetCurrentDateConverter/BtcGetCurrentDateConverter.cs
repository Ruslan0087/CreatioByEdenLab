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

	// Атрибут с именем макроса [CurrentDate].
	[ExpressionConverterAttribute("BtcGetCurrentDate")]
	// Класс должен реализовывать интерфейс IExpressionConverter.
	class BtcGetCurrentDateConverter : IExpressionConverter
	{
		private UserConnection _userConnection;

		// Реализация метода Evaluate интерфейса IExpressionConverter.
		public string Evaluate(object value, string arguments = "")
		{
			try
			{
				var date = DateTime.Now.ToString("dd.MM.yyyy");
				// Метод возвращает текущую дату.
				return date;
			}
			catch (Exception err)
			{
				return err.Message;
			}
		}
		
		
	}
}